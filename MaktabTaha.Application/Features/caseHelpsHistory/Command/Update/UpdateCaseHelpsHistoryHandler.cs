//using AutoMapper;
//using MaktabTaha.Application.Helpers;
//using MaktabTaha.Application.Interfaces.Repositories;
//using MaktabTaha.Domain.Entites;
//using MediatR;

//namespace MaktabTaha.Application.Features.caseHelpsHistory.Command.Update
//{
//    public class UpdateCaseHelpsHistoryHandler : IRequestHandler<UpdateCaseHelpsHistoryCommand, OperationResult<CaseHelpsHistory>>
//    {
//        private readonly ICaseHelpsHistoryRepository _caseHelpsHistoryRepository;
//        private readonly IMapper _mapper;

//        public UpdateCaseHelpsHistoryHandler(ICaseHelpsHistoryRepository caseHelpsHistoryRepository, IMapper mapper)
//        {
//            _caseHelpsHistoryRepository = caseHelpsHistoryRepository;
//            _mapper = mapper;
//        }

//        public async Task<OperationResult<CaseHelpsHistory>> Handle(UpdateCaseHelpsHistoryCommand request, CancellationToken cancellationToken)
//        {
//            var operation = new OperationResult<CaseHelpsHistory>();

//            var caseHistory = await _caseHelpsHistoryRepository.FirstOrDefault(x => x.Id == request.Id);
//            if (caseHistory == null) return operation.Failure("سابقه کمک ها به این پرونده یافت نشد");
//        }
//    }
//}
