using Domain.TheKhacHang;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.BMIs
{
    public class CardTypeRepository : GenericRepository<CardType, int>, ITransientDependency
    {
        public CardTypeRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }

    public class CustomerCardRepository : GenericRepository<CustomerCard, int>, ITransientDependency
    {
        public CustomerCardRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }

    public class CustomerCardDepositRepository : GenericRepository<CustomerCardDeposit, int>, ITransientDependency
    {
        public CustomerCardDepositRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }

    public class CustomerCardPaymentRepository : GenericRepository<CustomerCardPayment, int>, ITransientDependency
    {
        public CustomerCardPaymentRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }

    public class AttachFileRepository : GenericRepository<AttachFile, int>, ITransientDependency
    {
        public AttachFileRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}
