using System;
using Core.Enum;

namespace Contract.UserReviews
{
    public class UserReviewReportDto
    {
       //bar chart by employee 
        public List<EmployeeReview> EmployeeReviews { get; set; } = new List<EmployeeReview>();
       //pie chart by levelsatisfastion
        public List<TypeOfReview> TypeOfReviews { get; set; } = new List<TypeOfReview>();
    }

    public class EmployeeReview
    {
        public Guid UserId{set;get;}
        public string UserFullName{set;get;}
        public int TotalReviews{set;get;}
        public decimal AvgReviews{set;get;}
    }
    public class TypeOfReview
    {
        public string LevelSatisfaction {set; get;}
        public int TotalReviews{set;get;}
    }
}