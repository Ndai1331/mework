using Contract;
using Contract.BloodPressures;
using Contract.BloodPressureServices;
using Contract.Dashboards;
using Contract.DoctorInfos;
using Core.Const;
using Core.Exceptions;
using Domain.BloodPressures;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BloodPressures;
using SqlServ4r.Repository.DoctorInfos;
using SqlServ4r.Repository.DoctorServices;
using SqlServ4r.Repository.DoctorSpecialties;
using SqlServ4r.Repository.GlycemicIndexs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Dashboards
{
	public class DashboardService : ServiceBase, IDashboardService, ITransientDependency
    {
        private readonly DoctorInfoRepository _doctorInfoRepository;


        public DashboardService(DoctorInfoRepository doctorInfoRepository)
        {
            _doctorInfoRepository = doctorInfoRepository;
        }

        public async Task<ReportDashBoardDto> GetDataDashBoard(BaseFilterByDateTimeDto filter)
        {
            var doctorInfos = await _doctorInfoRepository.GetDataDashBoard(filter);
            return doctorInfos;
        }
    }
}