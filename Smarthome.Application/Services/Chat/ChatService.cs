using Smarthome.Application.DTOs.Chat;
using Smarthome.Domain.Entities.Chat;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChatService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ChatMessageDto> SaveMessageAsync(string sessionId, int? userId, string senderName, string content, bool isFromAdmin)
        {
            var msg = new ChatMessage
            {
                SessionId = sessionId,
                UserId = userId,
                SenderName = senderName,
                Content = content,
                IsFromAdmin = isFromAdmin,
                IsRead = false,
                CreatedDate = DateTime.Now
            };
            await _unitOfWork.Repository<ChatMessage>().AddAsync(msg);
            await _unitOfWork.CompleteAsync();

            return ToDto(msg);
        }

        public async Task<ChatMessageDto> SaveMessageWithFileAsync(string sessionId, int? userId, string senderName, string content, bool isFromAdmin, string fileUrl, string fileName, string fileType, long fileSize, int messageType)
        {
            var msg = new ChatMessage
            {
                SessionId = sessionId,
                UserId = userId,
                SenderName = senderName,
                Content = content,
                IsFromAdmin = isFromAdmin,
                IsRead = false,
                CreatedDate = DateTime.Now,
                FileUrl = fileUrl,
                FileName = fileName,
                FileType = fileType,
                FileSize = fileSize,
                MessageType = (MessageType)messageType
            };
            await _unitOfWork.Repository<ChatMessage>().AddAsync(msg);
            await _unitOfWork.CompleteAsync();

            return ToDto(msg);
        }

        public async Task<IEnumerable<ChatMessageDto>> GetSessionMessagesAsync(string sessionId)
        {
            var msgs = await _unitOfWork.Repository<ChatMessage>().FindAsync(m => m.SessionId == sessionId);
            return msgs.OrderBy(m => m.CreatedDate).Select(ToDto).ToList();
        }

        public async Task<PagedMessagesDto> GetSessionMessagesPagedAsync(string sessionId, int page, int pageSize)
        {
            var all = await _unitOfWork.Repository<ChatMessage>().FindAsync(m => m.SessionId == sessionId);
            var ordered = all.OrderByDescending(m => m.CreatedDate).ToList();
            var total = ordered.Count;
            var items = ordered.Skip((page - 1) * pageSize).Take(pageSize)
                               .OrderBy(m => m.CreatedDate)
                               .Select(ToDto).ToList();
            return new PagedMessagesDto
            {
                Messages = items,
                HasMore = (page * pageSize) < total,
                TotalCount = total
            };
        }

        public async Task<IEnumerable<ChatSessionDto>> GetAllSessionsAsync()
        {
            var all = await _unitOfWork.Repository<ChatMessage>().GetAllAsync();

            return all
                .GroupBy(m => m.SessionId)
                .Select(g =>
                {
                    var last = g.OrderByDescending(m => m.CreatedDate).First();
                    var firstName = g.Where(m => !m.IsFromAdmin).Select(m => m.SenderName).FirstOrDefault() ?? "Khách";
                    return new ChatSessionDto
                    {
                        SessionId = g.Key,
                        UserName = firstName,
                        UserId = g.FirstOrDefault(m => m.UserId.HasValue)?.UserId,
                        LastMessage = last.Content,
                        LastMessageTime = last.CreatedDate,
                        UnreadCount = g.Count(m => !m.IsRead && !m.IsFromAdmin)
                    };
                })
                .OrderByDescending(s => s.LastMessageTime)
                .ToList();
        }

        public async Task MarkSessionAsReadAsync(string sessionId)
        {
            var unread = await _unitOfWork.Repository<ChatMessage>().FindAsync(m => m.SessionId == sessionId && !m.IsRead && !m.IsFromAdmin);
            foreach (var m in unread)
            {
                m.IsRead = true;
                _unitOfWork.Repository<ChatMessage>().Update(m);
            }
            await _unitOfWork.CompleteAsync();
        }

        public async Task<int?> GetSessionUserIdAsync(string sessionId)
        {
            var msgs = await _unitOfWork.Repository<ChatMessage>().FindAsync(m => m.SessionId == sessionId && m.UserId.HasValue);
            return msgs.FirstOrDefault()?.UserId;
        }

        private static ChatMessageDto ToDto(ChatMessage m) => new()
        {
            Id = m.Id,
            SessionId = m.SessionId,
            UserId = m.UserId,
            SenderName = m.SenderName,
            Content = m.Content,
            IsFromAdmin = m.IsFromAdmin,
            IsRead = m.IsRead,
            CreatedDate = m.CreatedDate,
            FileUrl = m.FileUrl,
            FileName = m.FileName,
            FileType = m.FileType,
            FileSize = m.FileSize,
            MessageType = (int)m.MessageType
        };
    }
}
