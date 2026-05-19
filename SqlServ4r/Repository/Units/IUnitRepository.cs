using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Units;
using Contract.UnitStatistics;
using Domain.UnitReviewDetails;
using Domain.Units;

namespace SqlServ4r.Repository.Units
{
    public interface IUnitRepository
    {
       List<(Unit Unit, IEnumerable<UnitReviewDetail> UnitReviewDetails)> GetUnitsWithNavProperties(UnitStatisticsFilter input);
       
      Task<List<UnitWithNavProperties>> GetUnitsWithNavProperties(UnitFilter input);

    }
}