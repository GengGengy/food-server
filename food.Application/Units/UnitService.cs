using food.Application.Infrastructure;
using food.Application.Infrastructure.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Units
{
    public class UnitService : IUnitService
    {
        private readonly ILogger<UnitService> _logger;
        private readonly IUnitRepository _unitRepository;
        private readonly ICurrentUser _currentUser;

        public UnitService(ILogger<UnitService> logger, IUnitRepository unitRepository, ICurrentUser currentUser)
        {
            _logger = logger;
            _unitRepository = unitRepository;
            _currentUser = currentUser;
        }

        public async Task<>
    }
}
