using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;
using System.Runtime.CompilerServices;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Update
{
    public class UpdateLifePensionPayHandler : IRequestHandler<UpdateLifePensionPayCommand, OperationResult<LifePensionPay>>
    {
        private readonly ILifePensionPayRepository _lifePensionPayRepository;
        private readonly IMapper _mapper;

        public UpdateLifePensionPayHandler(ILifePensionPayRepository lifePensionPayRepository, IMapper mapper)
        {
            _lifePensionPayRepository = lifePensionPayRepository;
            _mapper = mapper;
        }

        public async Task<OperationResult<LifePensionPay>> Handle(UpdateLifePensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<LifePensionPay>();
            var pensionPay = await _lifePensionPayRepository.FirstOrDefault(x => x.Id == request.Id);
            if (pensionPay == null) return operation.Failure("پرداخت مستمری معیشتی یافت نشد");

            _mapper.Map(request, pensionPay);
            await _lifePensionPayRepository.Update(pensionPay);
            return operation.Succedded(pensionPay);
        }
    }
}
