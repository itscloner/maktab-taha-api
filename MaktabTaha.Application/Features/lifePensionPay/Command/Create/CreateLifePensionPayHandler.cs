using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.lifePensionPay.Command.Create
{
    public class CreateLifePensionPayHandler : IRequestHandler<CreateLifePensionPayCommand, OperationResult<bool>>
    {
        private readonly ILifePensionPayRepository _LifePensionPayRepository;
        private readonly ILifePensionRepository _lifePensionRepository;

        public CreateLifePensionPayHandler(ILifePensionPayRepository lifePensionPayRepository, ILifePensionRepository lifePensionRepository)
        {
            _LifePensionPayRepository = lifePensionPayRepository;
            _lifePensionRepository = lifePensionRepository;
        }

        public async Task<OperationResult<bool>> Handle(CreateLifePensionPayCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<bool>();
            var currentStage = DateTime.Now.Year * 100 + DateTime.Now.Month;
            var requestCount = request.CreateList.Count;
            var paidCount = 0;

            foreach (var item in request.CreateList)
            {
                var lifePension = await _lifePensionRepository.FirstOrDefault(x => x.Id == item.LifePensionId);
                var lifePensionPays = await _LifePensionPayRepository.GetLifePensionPaysForNotPaid(item.LifePensionId);
                var PaidLifePension = lifePensionPays.Any(x => x.Stage == item.Stage);

                if ((item.Stage == currentStage) && lifePension.LivePensionStatus == LifePensionStatusEnum.Active && !PaidLifePension)
                {
                    
                    var lifePensionPay = new LifePensionPay
                    {
                        LifePensionId = item.LifePensionId,
                        PayDate = DateTime.Now,
                        CaseNumber = item.CaseNumber,
                        MonthlyMoneyAmount = item.Money,
                        Year = item.Year,
                        Month = item.Month,
                        Stage = item.Stage,
                    };
                    await _LifePensionPayRepository.Create(lifePensionPay);
                    paidCount++;
                }
            }

            return operation.Succedded(true, $"{paidCount} تا از {requestCount} تا مستمری معیشتی پرداخت شد");

        }
    }
}
