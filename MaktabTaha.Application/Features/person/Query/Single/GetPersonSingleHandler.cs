using AutoMapper;
using MaktabTaha.Application.DTO_s.donor.Single;
using MaktabTaha.Application.DTO_s.person.Single;
using MaktabTaha.Application.Helpers;
using MaktabTaha.Application.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Application.Features.person.Query.Single
{
    public class GetPersonSingleHandler : IRequestHandler<GetPersonSingleCommand, OperationResult<PersonSingleDTO>>
    {
        private readonly IPersonRepository _repository;
        private readonly IMapper _mapper;

        public GetPersonSingleHandler(IPersonRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OperationResult<PersonSingleDTO>> Handle(GetPersonSingleCommand request, CancellationToken cancellationToken)
        {
            var operation = new OperationResult<PersonSingleDTO>();

            var person = await _repository.ProjectToFirstOrDefaultAsync<PersonSingleDTO>(x => x.Id == request.Id,
                                                                                            _mapper.ConfigurationProvider); ;
            if (person == null) return operation.Failure("شخص یافت نشد");

            return operation.Succedded(person);
        }
    }
}
