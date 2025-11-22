using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

using CMCS.Prototype.Controllers;
using CMCS.Prototype.Data;
using CMCS.Prototype.Models;

namespace CMCS.Prototype.Tests
{
    public class ClaimControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly Mock<IWebHostEnvironment> _mockEnv;
        private readonly ClaimController _controller;

        public ClaimControllerTests()
        {
            // create unique in-memory DB per test class
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "CMCS_TestDb_" + Guid.NewGuid().ToString("N"))
                .Options;

            _context = new ApplicationDbContext(options);

            _mockEnv = new Mock<IWebHostEnvironment>();
            _mockEnv.Setup(e => e.WebRootPath).Returns(Path.GetTempPath());

            // seed sample data if tests rely on it
            SeedTestData(_context);

            _controller = new ClaimController(_context, _mockEnv.Object);
        }

        private void SeedTestData(ApplicationDbContext ctx)
        {
            // add a lecturer (optional)
            if (!ctx.Lecturers.Any())
            {
                ctx.Lecturers.Add(new Lecturer { FullName = "Test Lecturer", HourlyRate = 100.0, Email = "t@example.com" });
                ctx.SaveChanges();
            }

            // ensure uploads folder exists for download tests
            Directory.CreateDirectory(Path.Combine(_mockEnv.Object.WebRootPath, "uploads"));
        }

        public void Dispose()
        {
            // cleanup DB
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region Submit Tests

        [Fact]
        public async Task Submit_ValidClaim_AddsClaimAndRedirects()
        {
            // Arrange
            var claim = new Claim
            {
                ClaimMonth = "2025-11",
                Hours = 10,
                HourlyRate = 100
            };
            var files = new List<IFormFile>();

            // Act
            var result = await _controller.Submit(claim, files);

            // Assert redirect to Details (EF controller redirects to Details)
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);

            // Verify saved in DB
            var saved = _context.Claims.Include(c => c.Documents).ToList();
            Assert.Single(saved);
            Assert.Equal("Submitted", saved[0].Status);
        }

        [Fact]
        public async Task Submit_InvalidClaim_ReturnsViewWithModel()
        {
            // Arrange - invalid fields
            var claim = new Claim
            {
                ClaimMonth = "", // invalid
                Hours = -5,
                HourlyRate = 100
            };
            var files = new List<IFormFile>();

            // Act
            var result = await _controller.Submit(claim, files);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Claim>(viewResult.Model);
            Assert.Equal(claim, model);

            // Nothing saved
            var saved = _context.Claims.ToList();
            Assert.Empty(saved);
        }

        [Fact]
        public async Task Submit_ValidClaim_WithFile_AddsDocument()
        {
            // Arrange
            var claim = new Claim
            {
                ClaimMonth = "2025-11",
                Hours = 8,
                HourlyRate = 50
            };

            // create a fake IFormFile using memory stream
            var content = "Hello World from a fake file";
            var fileName = "test.pdf";
            var ms = new MemoryStream();
            var writer = new StreamWriter(ms);
            writer.Write(content);
            writer.Flush();
            ms.Position = 0;

            var formFile = new FormFile(ms, 0, ms.Length, "files", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/pdf"
            };

            var files = new List<IFormFile> { formFile };

            // Act
            var result = await _controller.Submit(claim, files);

            // Assert redirect
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);

            // Verify saved claim and document in DB
            var saved = _context.Claims.Include(c => c.Documents).ToList();
            Assert.Single(saved);
            var savedClaim = saved[0];
            Assert.Single(savedClaim.Documents);
            Assert.Equal(fileName, savedClaim.Documents[0].FileName);

            // cleanup underlying file
            var uploadedPath = Path.Combine(_mockEnv.Object.WebRootPath, "uploads", savedClaim.Documents[0].StoredFileName);
            if (File.Exists(uploadedPath)) File.Delete(uploadedPath);
        }

        #endregion

        #region Approve Tests

        [Fact]
        public async Task Approve_AsCoordinator_UpdatesStatusAndAudit()
        {
            // Arrange: create claim in DB
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 5, HourlyRate = 100, Status = "Submitted", AuditTrail = new List<string>() };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Approve(claim.Id, "ProjectCoordinator");

            // Assert
            var updated = await _context.Claims.FindAsync(claim.Id);
            Assert.Equal("CoordinatorReview", updated.Status);
            Assert.NotNull(updated.AuditTrail);
            Assert.Contains(updated.AuditTrail, a => a.Contains("Approved by Coordinator"));

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CoordinatorList", redirect.ActionName);
        }

        [Fact]
        public async Task Approve_AsManager_UpdatesStatusAndAudit()
        {
            // Arrange
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 5, HourlyRate = 100, Status = "CoordinatorReview", AuditTrail = new List<string>() };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Approve(claim.Id, "AcademicManager");

            // Assert
            var updated = await _context.Claims.FindAsync(claim.Id);
            Assert.Equal("Approved", updated.Status);
            Assert.NotNull(updated.AuditTrail);
            Assert.Contains(updated.AuditTrail, a => a.Contains("Approved by Manager"));

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("ManagerList", redirect.ActionName);
        }

        #endregion

        #region Reject Tests

        [Fact]
        public async Task Reject_AsCoordinator_UpdatesStatusAndComment()
        {
            // Arrange
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 1, HourlyRate = 50, Status = "Submitted", AuditTrail = new List<string>() };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Reject(claim.Id, "ProjectCoordinator", "Missing documents");

            // Assert
            var updated = await _context.Claims.FindAsync(claim.Id);
            Assert.Equal("Rejected", updated.Status);
            Assert.Equal("Missing documents", updated.CoordinatorComment);
            Assert.NotNull(updated.AuditTrail);
            Assert.Contains(updated.AuditTrail, a => a.Contains("Rejected by ProjectCoordinator"));
        }

        [Fact]
        public async Task Reject_AsManager_UpdatesStatusAndComment()
        {
            // Arrange
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 2, HourlyRate = 50, Status = "CoordinatorReview", AuditTrail = new List<string>() };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Reject(claim.Id, "AcademicManager", "Incorrect hours");

            // Assert
            var updated = await _context.Claims.FindAsync(claim.Id);
            Assert.Equal("Rejected", updated.Status);
            Assert.Equal("Incorrect hours", updated.ManagerComment);
            Assert.NotNull(updated.AuditTrail);
            Assert.Contains(updated.AuditTrail, a => a.Contains("Rejected by AcademicManager"));
        }

        #endregion

        #region DownloadDocument Tests

        [Fact]
        public async Task DownloadDocument_ReturnsFile_WhenExists()
        {
            // Arrange: create claim + doc in DB
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 5, HourlyRate = 50, Status = "Submitted" };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            var doc = new ClaimDocument
            {
                ClaimId = claim.Id,
                FileName = "test.pdf",
                StoredFileName = "test-stored.pdf",
                ContentType = "application/pdf",
                Size = 100
            };
            _context.ClaimDocuments.Add(doc);
            await _context.SaveChangesAsync();

            // Write physical file
            var filePath = Path.Combine(_mockEnv.Object.WebRootPath, "uploads", doc.StoredFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            await File.WriteAllTextAsync(filePath, "dummy content");

            // Act
            var result = await _controller.DownloadDocument(claim.Id, doc.Id);

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("application/pdf", fileResult.ContentType);
            Assert.Equal("test.pdf", fileResult.FileDownloadName);

            // Cleanup
            File.Delete(filePath);
        }

        [Fact]
        public async Task DownloadDocument_ReturnsNotFound_WhenClaimMissing()
        {
            var result = await _controller.DownloadDocument(999, 1);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DownloadDocument_ReturnsNotFound_WhenDocMissing()
        {
            var claim = new Claim { ClaimMonth = "2025-11", Hours = 5, HourlyRate = 50, Status = "Submitted" };
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            var result = await _controller.DownloadDocument(claim.Id, 999);
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion
    }
}
