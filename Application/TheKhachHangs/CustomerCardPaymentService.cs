using Contract;
using Contract.TheKhachHang;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.TheKhacHang;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Table;
using SqlServ4r.Repository.BMIs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.TheKhachHangs
{
    public class CustomerCardPaymentService : ServiceBase, ICustomerCardPaymentService, ITransientDependency
    {
        private readonly CustomerCardPaymentRepository _customerCardPaymentRepository;
        private readonly AttachFileRepository _attachFileRepository;
        private readonly CustomerCardRepository _customerCardRepository;
        public CustomerCardPaymentService(CustomerCardPaymentRepository customerCardPaymentRepository, AttachFileRepository attachFileRepository,
            CustomerCardRepository customerCardRepository)
        {
            _customerCardPaymentRepository = customerCardPaymentRepository;
            _attachFileRepository = attachFileRepository;
            _customerCardRepository = customerCardRepository;
        }


        public async Task<ApiResponseBase<CustomerCardPaymentDto>> CreateAsync(CreateUpdateCustomerCardPaymentDto input)
        {
            ApiResponseBase<CustomerCardPaymentDto> result = new ApiResponseBase<CustomerCardPaymentDto>();
            try
            {
                var customerCardPayment = ObjectMapper.Map<CreateUpdateCustomerCardPaymentDto, CustomerCardPayment>(input);
                await _customerCardPaymentRepository.AddAsync(customerCardPayment);

                var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == input.CustomerCardId);
                if (customerCard != null)
                {
                    customerCard.Balance -= input.PaymentAmount;
                    await _customerCardRepository.UpdateAsync(customerCard);
                }
                result.Data = ObjectMapper.Map<CustomerCardPayment, CustomerCardPaymentDto>(customerCardPayment);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }


        public async Task<ApiResponseBase<CustomerCardPaymentDto>> UpdateAsync(CreateUpdateCustomerCardPaymentDto input, int id)
        {
            ApiResponseBase<CustomerCardPaymentDto> result = new ApiResponseBase<CustomerCardPaymentDto>();
            try
            {
                var item = await _customerCardPaymentRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (item is null)
                {
                    result.Message = HttpMessage.NotFound;
                    return result;
                }

                var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == input.CustomerCardId);
                if (customerCard != null)
                {
                    customerCard.Balance += item.PaymentAmount;
                    customerCard.Balance -= input.PaymentAmount;
                    await _customerCardRepository.UpdateAsync(customerCard);
                }
                var customerCardPayment = ObjectMapper.Map(input, item);
                await _customerCardPaymentRepository.UpdateAsync(customerCardPayment);
                result.Data = ObjectMapper.Map<CustomerCardPayment, CustomerCardPaymentDto>(customerCardPayment);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task DeleteAsync(int id)
        {
            var customerCardPayment = await _customerCardPaymentRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (customerCardPayment is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var attachFiles = await _attachFileRepository.GetListAsync(x => x.CardPaymentId == id && x.AttachFileType == TheKHAttachFileType.Payment);
            if (attachFiles != null && attachFiles.Count > 0)
            {
                _attachFileRepository.RemoveRange(attachFiles);
            }

            var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == customerCardPayment.CustomerCardId);
            if (customerCard != null)
            {
                customerCard.Balance += customerCardPayment.PaymentAmount;
                await _customerCardRepository.UpdateAsync(customerCard);
            }
            _customerCardPaymentRepository.Remove(customerCardPayment);
        }

        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>> result = new ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>();

            try
            {
                result.Data = new SearchResponseDto<CustomerCardPaymentDto>();

                var customerCardPayments = _customerCardPaymentRepository
                    .GetQueryable()
                    .Include(x => x.AttachFiles)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.CardType)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.User)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.Company)
                    .AsQueryable()
                    .Where(x =>
                        (string.IsNullOrEmpty(filter.FilterText) ? 1 == 1 : (
                        x.InvoiceNo.Contains(filter.FilterText) ||
                        x.Description.Contains(filter.FilterText)))
                    &&
                    (filter.IntId.HasValue ? x.Id == filter.IntId : 1 == 1)
                    &&
                        x.PaymentDate >= filter.FromDate && x.PaymentDate <= filter.ToDate
                    &&
                    (string.IsNullOrEmpty(filter.InvoiceNo) ? 1 == 1 : (
                                x.InvoiceNo.Contains(filter.InvoiceNo)))

                    && (string.IsNullOrEmpty(filter.CustomerCardNo) ? 1 == 1 : (
                        x.CustomerCard != null ? x.CustomerCard.No.Contains(filter.CustomerCardNo) : false))

                    && (string.IsNullOrEmpty(filter.Description) ? 1 == 1 : (
                                x.Description.Contains(filter.Description)))

                    && (string.IsNullOrEmpty(filter.CashierName) ? 1 == 1 : (
                            x.CashierName.Contains(filter.CashierName)))
 && (string.IsNullOrEmpty(filter.UserCode) ? 1 == 1 : (
                            x.CustomerCard != null ? x.CustomerCard.User != null ? x.CustomerCard.User.UserCode.Equals(filter.UserCode) : false : false))


                    && (string.IsNullOrEmpty(filter.UserFullName) ? 1 == 1 : (
                                (x.CustomerCard != null ? (x.CustomerCard.User != null ? (x.CustomerCard.User.FirstName + " " + x.CustomerCard.User.LastName).Contains(filter.UserFullName) : false) : false)))
                    );

                result.Data.TotalItem = customerCardPayments.Count();

                if (filter.Take > 0)
                    customerCardPayments = customerCardPayments.OrderBy(x => x.CreatedDate).Skip(filter.Skip).Take(filter.Take);

                var data = ObjectMapper.Map<List<CustomerCardPayment>, List<CustomerCardPaymentDto>>(await customerCardPayments.ToListAsync());
                result.Data.Result = data;
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }


        public async Task<ApiResponseBase<byte[]>> ExportExcel(FilterByDateTimeDto filter)
        {
            ApiResponseBase<byte[]> result = new ApiResponseBase<byte[]>();
            try
            {
                var fromDate = filter.FromDate.Date; // set up fromdate 00:00:00
                var toDate = filter.ToDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59); // set up todate 23:59:59

                var customerCardPayments = _customerCardPaymentRepository
                    .GetQueryable()
                    .Include(x => x.AttachFiles)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.CardType)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.User)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.Company)
                    .AsQueryable()
                    .Where(x =>
                        x.PaymentDate >= fromDate && x.PaymentDate <= toDate
                    );
                var data = ObjectMapper.Map<List<CustomerCardPayment>, List<CustomerCardPaymentDto>>(await customerCardPayments.ToListAsync());


                // Generate Excel content
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using ExcelPackage pack = new ExcelPackage();

                ExcelWorksheet ws = pack.Workbook.Worksheets.Add(
                    DateTime.Now.ToString("yyyy-MM-dd")
                );

                ws.Column(1).Width = 10;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 25;
                ws.Column(4).Width = 25;
                ws.Column(5).Width = 25;
                ws.Column(6).Width = 15;
                ws.Column(7).Width = 15;
                ws.Column(8).Width = 15;


                ws.Cells["A1:B1"].Value = "BỆNH VIỆN 199";
                ws.Cells["A1:B1"].Style.Font.Bold = true;
                ws.Cells["A1:B1"].Style.Font.Size = 12;
                ws.Cells["A1:B1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["A1:B1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["A1:B1"].Style.Font.Name = "Times New Roman";
                ws.Cells["A1:B1"].Merge = true;


                ws.Cells["D1:H1"].Value = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM";
                ws.Cells["D1:H1"].Style.Font.Bold = true;
                ws.Cells["D1:H1"].Style.Font.Size = 12;
                ws.Cells["D1:H1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["D1:H1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["D1:H1"].Merge = true;
                ws.Cells["D1:H1"].Style.Font.Name = "Times New Roman";

                ws.Cells["D2:H2"].Value = "Độc lập - Tự do - Hạnh phúc";
                ws.Cells["D2:H2"].Style.Font.Bold = true;
                ws.Cells["D2:H2"].Style.Font.Size = 12;
                ws.Cells["D2:H2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["D2:H2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["D2:H2"].Merge = true;
                ws.Cells["D2:H2"].Style.Font.Name = "Times New Roman";



                ws.Cells["A3:H3"].Value = "BÁO CÁO CHI TIẾT THU CHI THẺ KHÁCH HÀNG							";
                ws.Cells["A3:H3"].Style.Font.Bold = true;
                ws.Cells["A3:H3"].Style.Font.Size = 14;
                ws.Cells["A3:H3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["A3:H3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["A3:H3"].Merge = true;
                ws.Cells["A3:H3"].Style.Font.Name = "Times New Roman";
                ws.Row(3).Height = 20;


                ws.Cells["A4:H4"].Value = $"Từ ngày: {fromDate.ToString("dd/MM/yyyy")}, đến ngày: {toDate.ToString("dd/MM/yyyy")}";
                ws.Cells["A4:H4"].Style.Font.Size = 14;
                ws.Cells["A4:H4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["A4:H4"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["A4:H4"].Merge = true;
                ws.Cells["A4:H4"].Style.Font.Name = "Times New Roman";
                ws.Row(4).Height = 20;


                ws.Cells["A6"].Value = "STT";
                ws.Cells["A6"].Style.Font.Size = 11;
                ws.Cells["A6"].Style.Font.Bold = true;
                ws.Cells["A6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["A6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["A6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["A6"].Style.Font.Name = "Times New Roman";


                ws.Cells["B6"].Value = "Mã khách hàng";
                ws.Cells["B6"].Style.Font.Size = 11;
                ws.Cells["B6"].Style.Font.Bold = true;
                ws.Cells["B6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["B6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["B6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["B6"].Style.Font.Name = "Times New Roman";


                ws.Cells["C6"].Value = "Tên khách hàng";
                ws.Cells["C6"].Style.Font.Size = 11;
                ws.Cells["C6"].Style.Font.Bold = true;
                ws.Cells["C6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["C6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["C6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["C6"].Style.Font.Name = "Times New Roman";

                ws.Cells["D6"].Value = "Mã hợp đồng";
                ws.Cells["D6"].Style.Font.Size = 11;
                ws.Cells["D6"].Style.Font.Bold = true;
                ws.Cells["D6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["D6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["D6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["D6"].Style.Font.Name = "Times New Roman";


                ws.Cells["E6"].Value = "Tên công ty";
                ws.Cells["E6"].Style.Font.Size = 11;
                ws.Cells["E6"].Style.Font.Bold = true;
                ws.Cells["E6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["E6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["E6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["E6"].Style.Font.Name = "Times New Roman";

                ws.Cells["F6"].Value = "Số tiền đầu kỳ";
                ws.Cells["F6"].Style.Font.Size = 11;
                ws.Cells["F6"].Style.Font.Bold = true;
                ws.Cells["F6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["F6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["F6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["F6"].Style.Font.Name = "Times New Roman";


                ws.Cells["G6"].Value = "Số tiền sử dụng";
                ws.Cells["G6"].Style.Font.Size = 11;
                ws.Cells["G6"].Style.Font.Bold = true;
                ws.Cells["G6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["G6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["G6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["G6"].Style.Font.Name = "Times New Roman";


                ws.Cells["H6"].Value = "Còn lại";
                ws.Cells["H6"].Style.Font.Size = 11;
                ws.Cells["H6"].Style.Font.Bold = true;
                ws.Cells["H6"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells["H6"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells["H6"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells["H6"].Style.Font.Name = "Times New Roman";


                int row = 7;
                for (int i = 0; i < data.Count; i++)
                {
                    ws.Cells[$"A{row}"].Value = i + 1;
                    ws.Cells[$"A{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"B{row}"].Value = data[i].CustomerCardNo;
                    ws.Cells[$"B{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"C{row}"].Value = data[i].UserFullName;
                    ws.Cells[$"C{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"D{row}"].Value = data[i].CompanyContractNo;
                    ws.Cells[$"D{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"E{row}"].Value = data[i].CompanyName;
                    ws.Cells[$"E{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"F{row}"].Value = data[i].AmountPresent;
                    ws.Cells[$"F{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"F{row}"].Style.Numberformat.Format = "#,##0";

                    ws.Cells[$"G{row}"].Value = data[i].PaymentAmount;
                    ws.Cells[$"G{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"G{row}"].Style.Numberformat.Format = "#,##0";

                    ws.Cells[$"H{row}"].Value = data[i].CardBalanceAmount;
                    ws.Cells[$"H{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"H{row}"].Style.Numberformat.Format = "#,##0";
                    row++;
                }

                ws.Cells[$"A{row}:C{row}"].Value = $"Tổng cộng:";
                ws.Cells[$"A{row}:C{row}"].Style.Font.Size = 11;
                ws.Cells[$"A{row}:C{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"A{row}:C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{row}:C{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"A{row}:C{row}"].Merge = true;
                ws.Cells[$"A{row}:C{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"A{row}:C{row}"].Style.Font.Bold = true;
                ws.Row(row).Height = 15;

                ws.Cells[$"D{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"E{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"F{row}"].Value = data.Sum(x => x.AmountPresent);
                ws.Cells[$"F{row}"].Style.Font.Size = 14;
                ws.Cells[$"F{row}"].Style.Numberformat.Format = "#,##0";
                ws.Cells[$"F{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"F{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"F{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"F{row}"].Style.Font.Bold = true;
                ws.Row(row).Height = 15;

                ws.Cells[$"G{row}"].Value = data.Sum(x => x.PaymentAmount);
                ws.Cells[$"G{row}"].Style.Numberformat.Format = "#,##0";
                ws.Cells[$"G{row}"].Style.Font.Size = 14;
                ws.Cells[$"G{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"G{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"G{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"G{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"G{row}"].Style.Font.Bold = true;
                ws.Row(row).Height = 15;
                ws.Cells[$"H{row}"].Value = data.Sum(x => x.CardBalanceAmount);
                ws.Cells[$"H{row}"].Style.Numberformat.Format = "#,##0";
                ws.Cells[$"H{row}"].Style.Font.Size = 14;
                ws.Cells[$"H{row}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"H{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"H{row}"].Style.Font.Bold = true;
                ws.Row(row).Height = 15;


                row += 2;
                ws.Cells[$"A{row}:D{row}"].Value = "LÃNH ĐẠO PHÒNG";
                ws.Cells[$"A{row}:D{row}"].Style.Font.Bold = true;
                ws.Cells[$"A{row}:D{row}"].Style.Font.Size = 11;
                ws.Cells[$"A{row}:D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{row}:D{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"A{row}:D{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"A{row}:D{row}"].Merge = true;

                ws.Cells[$"E{row}:H{row}"].Value = "NGƯỜI LẬP BIỂU";
                ws.Cells[$"E{row}:H{row}"].Style.Font.Bold = true;
                ws.Cells[$"E{row}:H{row}"].Style.Font.Size = 11;
                ws.Cells[$"E{row}:H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{row}:H{row}"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[$"E{row}:H{row}"].Style.Font.Name = "Times New Roman";
                ws.Cells[$"E{row}:H{row}"].Merge = true;

                result.Data = pack.GetAsByteArray();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

    }
}