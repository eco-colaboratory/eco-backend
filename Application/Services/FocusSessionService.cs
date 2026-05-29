using Application.DTOs.FocusSession;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    public class FocusSessionService : IFocusSessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FocusSessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> CreateAsync(string userId, CreateFocusSessionRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            var session = new FocusSession
            {
                UserId = userGuid,
                TargetDuration = request.TargetDuration,
                StartTime = DateTime.UtcNow,
                Status = FocusSessionStatus.IN_PROGRESS,
                Strikes = 0
            };

            await _unitOfWork.FocusSessions.AddAsync(session);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<FocusSessionDto>.Create(_mapper.Map<FocusSessionDto>(session)), null);
        }

        public async Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> CompleteAsync(string userId, string sessionId, UpdateFocusSessionRequest request)
            => await UpdateStatusAsync(userId, sessionId, request.Strikes, FocusSessionStatus.COMPLETED);

        public async Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> FailAsync(string userId, string sessionId, UpdateFocusSessionRequest request)
            => await UpdateStatusAsync(userId, sessionId, request.Strikes, FocusSessionStatus.FAILED);

        private async Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> UpdateStatusAsync(
            string userId, string sessionId, int strikes, FocusSessionStatus newStatus)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            if (!Guid.TryParse(sessionId, out var sessionGuid))
                return (null, ApiError.Create(400, "Invalid session id."));

            var session = await _unitOfWork.FocusSessions.GetByIdAsync(sessionGuid);
            if (session == null || session.IsDeleted)
                return (null, ApiError.Create(404, "Focus session not found."));

            if (session.UserId != userGuid)
                return (null, ApiError.Create(403, "Access denied."));

            if (session.Status != FocusSessionStatus.IN_PROGRESS)
                return (null, ApiError.Create(400, "Session is not in progress."));

            session.Strikes = strikes;
            session.Status = newStatus;
            _unitOfWork.FocusSessions.Update(session);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<FocusSessionDto>.Create(_mapper.Map<FocusSessionDto>(session)), null);
        }
    }
}
