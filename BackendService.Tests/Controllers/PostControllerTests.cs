using BackendService.BLL.Interfaces;
using BackendService.Common.DTO;
using BackendService.DAL.Models;
using BackendService.Tests.Factories;
using BackendService.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BackendService.Tests.Controllers
{
    [Collection("IntegrationTests")]
    public class PostControllerTests
    {
        private readonly HttpClient _client;
        private readonly ApplicationDbContext _dbContext;
        private readonly CustomWebApplicationFactory _factory;
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public PostControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _dbContext = factory.DbContext;
            _factory = factory;
		}

        [Fact]
        public async Task GetPosts_WithoutToken_Returns401()
        {
            var response = await _client.GetAsync("api/Post/list");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetPosts_WithReadRole_Returns200()
        {
            var token = await KeycloakTokenHelper.GetToken("user-test", "user-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("api/Post/list");
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CreatePost_WithReadRole_Returns403()
        {
            var token = await KeycloakTokenHelper.GetToken("user-test", "user-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var post = new PostEditDTO
            {
                Title = "Test",
                TextPost = "Test"
            };

            var content = new StringContent(JsonSerializer.Serialize(post), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Post", content);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreatePost_WithEditRole_Returns201()
        {
            var token = await KeycloakTokenHelper.GetToken("user-re-test", "user-re-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var post = new PostPendingEditDTO
            {
                Title = "Test",
                TextPost = "Test"
            };

            var content = new StringContent(JsonSerializer.Serialize(post), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Post", content);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var result = JsonSerializer.Deserialize<PostPendingEditDTO>(await response.Content.ReadAsStringAsync(), _jsonOptions);
            Assert.NotNull(result);
            Assert.Null(result.PostId);
        }

        [Fact]
        public async Task SavePostPending_RejectedPost_ResetsModerationState()
        {
            using var scope = _factory.Services.CreateScope();
            var logic = scope.ServiceProvider.GetRequiredService<IPostPendingLogic>();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            var userId = Guid.NewGuid();
            var messageId = Guid.NewGuid();

            var pending = new PostPendingEntity
            {
                Title = "Test",
                TextPost = "Test",
                UserId = userId,
                MessageId = messageId,
                Status = ModerationStatusEnum.Rejected,
                MessageStatus = MessageStatusEnum.Sent,
                RejectionReason = "Test reason",
                RetryCount = 2,
                DateModerate = DateTime.Now
            };

            dbContext.PostsPending.Add(pending);
            await dbContext.SaveChangesAsync();

            var post = new PostPendingEditDTO
            {
                Id = pending.Id,
                Title = "Updated title",
                TextPost = "Updated text"
            };

            await logic.SavePostPending(post, userId);

            var result = await dbContext.PostsPending
                .AsNoTracking()
                .SingleAsync(c => c.Id == pending.Id);

            Assert.NotEqual(messageId, result.MessageId);
            Assert.NotEqual(Guid.Empty, result.MessageId);
            Assert.Equal(ModerationStatusEnum.Pending, result.Status);
            Assert.Equal(MessageStatusEnum.Pending, result.MessageStatus);
            Assert.Null(result.RejectionReason);
            Assert.Equal(0, result.RetryCount);
            Assert.Null(result.DateModerate);
        }

        [Fact]
        public async Task RejectPost_StatusBecomesRejected()
        {
            var token = await KeycloakTokenHelper.GetToken("user-re-test", "user-re-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

			var post = new PostPendingEditDTO
            {
                Title = "Test",
                TextPost = "Test"
            };

            var content = new StringContent(JsonSerializer.Serialize(post), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Post", content);
            var created = JsonSerializer.Deserialize<PostPendingEditDTO>(await response.Content.ReadAsStringAsync(), _jsonOptions);
            var pendingId = created!.Id;

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var correlationId = await _dbContext.PostsPending
                .Where(c => c.Id == pendingId)
                .Select(c => c.MessageId)
                .SingleAsync();

            using var scope = _factory.Services.CreateScope();
            var logic = scope.ServiceProvider.GetRequiredService<IPostPendingLogic>();
			var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
			var expEvent = new PostModeratedEvent {
                PendingId = pendingId, 
                Status = ModerationStatusEnum.Rejected, 
                RejectionReason = "Test reason" 
            };

            await unitOfWork.ExecuteInTransactionAsync(async() =>
            {
                await logic.TryRejectPost(expEvent, correlationId);
            });

			var result = await _dbContext.PostsPending.FindAsync(pendingId);
            Assert.NotNull(result);
            Assert.Equal(ModerationStatusEnum.Rejected, result.Status);
        }

        [Fact]
        public async Task ApprovePost_DeletesPendingAndCreatesPost()
        {
            var token = await KeycloakTokenHelper.GetToken("user-re-test", "user-re-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var textPost = $"Test_{Guid.NewGuid()}";
            var post = new PostPendingEditDTO
            {
                Title = "Test",
                TextPost = textPost
            };

            var content = new StringContent(JsonSerializer.Serialize(post), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Post", content);
            var created = JsonSerializer.Deserialize<PostPendingEditDTO>(await response.Content.ReadAsStringAsync(), _jsonOptions);
            var pendingId = created!.Id;

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var correlationId = await _dbContext.PostsPending
                .Where(c => c.Id == pendingId)
                .Select(c => c.MessageId)
                .SingleAsync();

            using var scope = _factory.Services.CreateScope();
            var logic = scope.ServiceProvider.GetRequiredService<IPostPendingLogic>();
			var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
			var expEvent = new PostModeratedEvent { PendingId = pendingId, Status = ModerationStatusEnum.Approved };

            await unitOfWork.ExecuteInTransactionAsync(async() =>
            {
                await logic.TryApprovePost(pendingId, correlationId);
            });

			var deletedPendingPost = await _dbContext.PostsPending.FindAsync(pendingId);
            Assert.Null(deletedPendingPost);

            var approvedPost = await _dbContext.Posts.FirstOrDefaultAsync(c => c.TextPost == textPost);
            Assert.NotNull(approvedPost);
            Assert.Equal(textPost, approvedPost.TextPost);
            Assert.Equal("Test", approvedPost.Title);
        }

        [Fact]
        public async Task RejectPost_CorrelationIdMismatch_DoesNotChangeStatus()
        {
            var token = await KeycloakTokenHelper.GetToken("user-re-test", "user-re-test-pass");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var post = new PostPendingEditDTO
            {
                Title = "Test",
                TextPost = "Test"
            };

            var content = new StringContent(JsonSerializer.Serialize(post), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Post", content);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = JsonSerializer.Deserialize<PostPendingEditDTO>(await response.Content.ReadAsStringAsync(), _jsonOptions);
            var pendingId = created!.Id;

            using var scope = _factory.Services.CreateScope();
            var logic = scope.ServiceProvider.GetRequiredService<IPostPendingLogic>();
            var expEvent = new PostModeratedEvent { PendingId = pendingId, Status = ModerationStatusEnum.Rejected, RejectionReason = "Test reason" };

            var rejected = await logic.TryRejectPost(expEvent, Guid.NewGuid());

            Assert.False(rejected);

            var result = await _dbContext.PostsPending.FindAsync(pendingId);
            Assert.NotNull(result);
            Assert.Equal(ModerationStatusEnum.Pending, result.Status);
            Assert.Null(result.RejectionReason);
        }
    }
}
