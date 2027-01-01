using AutoMapper;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.donor.Command.Create
{
    public class CreateDonorHandler : IRequestHandler<CreateDonorCommand, OperationResult<Donor>>
    {
        private readonly IDonorRepository _repository;
        private readonly IMapper _mapper;

        public CreateDonorHandler(IDonorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<Donor>> Handle(CreateDonorCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<Donor>();

            if (request.NationalCode != null)
            {
                var donor = await _repository.Exists(x => x.NationalCode == request.NationalCode);
                if (donor) return operation.Failure("این خیر با این کد ملی موجود میباشد");
            }

            var mappedData = _mapper.Map<Donor>(request);

            await _repository.Create(mappedData);
            return operation.Succedded(mappedData);
        }
    }
}
