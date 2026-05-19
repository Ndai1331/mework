using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Contract;
using Contract.UserReviews;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.UserReviews;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.UserReviews;
using Volo.Abp.DependencyInjection;

namespace Application.UserReviews
{
    public class UserReviewService : ServiceBase , IUserReviewService,ITransientDependency
    {
        public UserReviewRepository _userReviewRepository;
        public UserReviewService(UserReviewRepository userReviewRepository)
        {
            _userReviewRepository = userReviewRepository;
        }

        public async Task<List<UserReviewWithNavigationPropertiesDto>> GetListWithNavigationPropertiesAsync(UserReviewFilter filter)
        {
            var result = await _userReviewRepository
                .GetWithNavigationProperties(filter.UserId,filter.StartDay, filter.EndDay);
            return ObjectMapper.Map<List<UserReviewWithNavigationProperties>,List<UserReviewWithNavigationPropertiesDto>>(result);
        }

        public async Task<ApiResponseBase<List<UserReviewDto>>> GetListAsync(UserReviewFilter filter)
        {   
            ApiResponseBase<List<UserReviewDto>> result = new ApiResponseBase<List<UserReviewDto>>();
            var query =  _userReviewRepository.GetQueryable()
                .Include(x=>x.ReviewedPerson)
                .WhereIf(filter.UserId.HasValue,x=>x.ReviewedPersonId == filter.UserId)
                .WhereIf(!string.IsNullOrEmpty(filter.UserFullName), x=>x.ReviewedPerson != null ? 
                    (x.ReviewedPerson.LastName + " " + x.ReviewedPerson.FirstName).Contains(filter.UserFullName) : false )
                .WhereIf(!string.IsNullOrEmpty(filter.Note),x=>x.Note.Contains(filter.Note))
                .WhereIf(!string.IsNullOrEmpty(filter.AttachedImageURL),x=>x.AttachedImageURL.Contains(filter.AttachedImageURL))
                .WhereIf(!string.IsNullOrEmpty(filter.ReviewerPhone),x=>x.ReviewerPhone.Contains(filter.ReviewerPhone))
                .WhereIf(!string.IsNullOrEmpty(filter.ReviewerFullName),x=>x.ReviewerFullName.Contains(filter.ReviewerFullName))
                .WhereIf(filter.LevelSatisfactionType.HasValue,x=>x.LevelSatisfaction == filter.LevelSatisfactionType)
                .WhereIf(filter.StartDay.HasValue && filter.EndDay.HasValue,x=>x.ReviewDate >= filter.StartDay && x.ReviewDate <= filter.EndDay)
                .OrderByDescending(x=>x.ReviewDate);
            result.TotalItems = await query.CountAsync();
            var datas = await query
                .Skip(filter.Skip)
                .Take(filter.Take)
                .ToListAsync();

            result.Data = ObjectMapper.Map<List<UserReview>,List<UserReviewDto>>(datas);
            
            return result;
        }


        public async Task<ApiResponseBase<UserReviewReportDto>> GetReportAsync(UserReviewFilter filter)
        {   
            ApiResponseBase<UserReviewReportDto> result = new ApiResponseBase<UserReviewReportDto>();

            var query =  _userReviewRepository.GetQueryable()
                .Include(x=>x.ReviewedPerson)
                .WhereIf(filter.UserId.HasValue,x=>x.ReviewedPersonId == filter.UserId)
                .WhereIf(!string.IsNullOrEmpty(filter.UserFullName), x=>x.ReviewedPerson != null ? 
                    (x.ReviewedPerson.LastName + " " + x.ReviewedPerson.FirstName).Contains(filter.UserFullName) : false )
                .WhereIf(!string.IsNullOrEmpty(filter.Note),x=>x.Note.Contains(filter.Note))
                .WhereIf(!string.IsNullOrEmpty(filter.AttachedImageURL),x=>x.AttachedImageURL.Contains(filter.AttachedImageURL))
                .WhereIf(!string.IsNullOrEmpty(filter.ReviewerPhone),x=>x.ReviewerPhone.Contains(filter.ReviewerPhone))
                .WhereIf(!string.IsNullOrEmpty(filter.ReviewerFullName),x=>x.ReviewerFullName.Contains(filter.ReviewerFullName))
                .WhereIf(filter.LevelSatisfactionType.HasValue,x=>x.LevelSatisfaction == filter.LevelSatisfactionType)
                .WhereIf(filter.StartDay.HasValue && filter.EndDay.HasValue,x=>x.ReviewDate >= filter.StartDay && x.ReviewDate <= filter.EndDay)
                .OrderByDescending(x=>x.ReviewDate);

            var employeeReviews = await query.GroupBy(x=>x.ReviewedPersonId)
                .Select(x=>new EmployeeReview{
                    UserId = x.Key,
                    UserFullName =  x.FirstOrDefault() != null ? x.FirstOrDefault().ReviewedPerson.LastName + " " + x.FirstOrDefault().ReviewedPerson.FirstName : ""    ,
                    TotalReviews = x.Count(),
                    AvgReviews =x.Count() > 0 ?  Math.Round((decimal)(x.Sum(y=> (int)y.LevelSatisfaction) /  x.Count()),2) : 0,
                }).ToListAsync();

            var typeOfReviews = await query.GroupBy(x=>x.LevelSatisfaction)
                .Select(x=>new TypeOfReview{
                    LevelSatisfaction = ((LevelSatisfactionType)(x.Key)).ToString(),
                    TotalReviews = x.Count()
                }).ToListAsync();

            result.Data = new UserReviewReportDto{
                EmployeeReviews = employeeReviews,
                TypeOfReviews = typeOfReviews
            };
            
            return result;
        }

        public async Task<UserReviewDto> CreateAsync(CreateUpdateUserReviewDto input)
        {
            try{
                if(input.ReviewedPersonId == input.ReviewerId) throw new GlobalException(HttpMessage.UserReview.ReviewYourSelf, HttpStatusCode.BadRequest);

            var startDay = DateTime.Now.Date;
            var endDay = DateTime.Now.Date.Add(new TimeSpan(23, 59, 59));
            
           var review = ObjectMapper.Map<CreateUpdateUserReviewDto, UserReview>(input);
          
             await _userReviewRepository.InsertAsync(review);
             return ObjectMapper.Map<UserReview, UserReviewDto>(review);
            }
            catch(Exception ex)
            {
                throw new GlobalException(ex.Message, HttpStatusCode.BadRequest);
            }
        }

        public async Task<UserReviewDto> UpdateAsync(CreateUpdateUserReviewDto input, Guid id)
        {
            var item = await _userReviewRepository.FirstOrDefaultAsync(x => x.Id == id);
            
            if(item is null)  throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            
            var review = ObjectMapper.Map(input,item);
            await _userReviewRepository.UpdateAsync(review);
            return ObjectMapper.Map<UserReview, UserReviewDto>(review);
        }

        public async Task DeleteAsync(Guid id)
        {
            var item = await _userReviewRepository.FirstOrDefaultAsync(x => x.Id == id);
            if(item is null)  throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            _userReviewRepository.Remove(item);
        }
    }
}