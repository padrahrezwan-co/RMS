using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using RMS.Controllers.BarAvordUser.Dto;
using RMS.Controllers.BaseInfo.Dto;
using RMS.Controllers.Operation.Dto;
using RMS.Controllers.PaymanKar.Dto;
using RMS.Models.Common;
using RMS.Models.Common.Dto;
using RMS.Models.Entity;
using System.ComponentModel.Design;
using static RMS.Models.Common.EnumForEntity;
using static Stimulsoft.Report.Export.StiBidirectionalConvert;
using static Stimulsoft.Report.StiRecentConnections;

namespace RMS.Controllers.PaymanKar;

public class PishnahadGhaymatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    private readonly ApplicationDbContext _context = context;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public IActionResult Index()
    {
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_viewPishnahadGhaymatForm");

        return PartialView();
    }

    [HttpPost]
    public async Task<JsonResult> SetMablaghPishnahadi([FromBody] RequestSetMablaghPishnahadiDto request)
    {
        Guid ItemId = request.ItemId;
        decimal txtValue = request.txtValue;

        if (txtValue != 0)
        {
            decimal Zarib = 0;
            clsZaribPishnahadiPaymanKarFosoul? zaribPishnahadiPaymanKarFosoul = await _context.ZaribPishnahadiPaymanKarFosouls.FirstOrDefaultAsync(x => x.ID == request.ItemId);
            if (zaribPishnahadiPaymanKarFosoul != null)
            {
                Zarib = txtValue / zaribPishnahadiPaymanKarFosoul.BaravordFaslBaZarib;

                _context.Entry(zaribPishnahadiPaymanKarFosoul).CurrentValues.SetValues(new
                {
                    PishnahadPaymanKar = txtValue,
                    ZaribJoz = Zarib
                });

                await _context.SaveChangesAsync();


            }
            return new JsonResult("OK_" + Zarib);
        }
        else
            return new JsonResult("NOK");
    }

    [HttpPost]
    public async Task<JsonResult> SetMablaghPishnahadiTajhiz([FromBody] RequestSetMablaghPishnahadiTajhizDto request)
    {
        Guid BarAvordUserId = request.BarAvordUserId;
        decimal txtValue = request.txtValue;
        Guid? CompanyId = new Guid();


        if (txtValue != 0)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                CompanyId = _context.UserDetails.First(x => x.UserId == user.Id).CompanyId;

            }

            List<ZaribPishnahadiPaymanKarDto> zaribPishnahadiPaymanKars = _context.ZaribPishnahadiPaymanKarFosouls
            .Include(x => x.ZaribPishnahadiPaymanKar).Where(x => x.ZaribPishnahadiPaymanKar.BarAvordUserId == BarAvordUserId && x.ZaribPishnahadiPaymanKar.CompanyId == CompanyId && x.Code == "99")
            .Select(x => new ZaribPishnahadiPaymanKarDto
            {
                ID = x.ZaribPishnahadiPaymanKar.ID,
                BaravordFasl = x.BaravordFasl,
                BaravordFaslBaZarib = x.BaravordFaslBaZarib,
                Code = x.Code,
                PishnahadPaymanKar = x.PishnahadPaymanKar,
                Title = x.Title,
                ZaribJoz = x.ZaribJoz
            }).ToList();

            decimal SumBaravordFaslTajhiz = zaribPishnahadiPaymanKars.Sum(x => x.BaravordFasl);
            decimal SumBaravordFaslBaZaribTajhiz = zaribPishnahadiPaymanKars.Sum(x => x.BaravordFaslBaZarib);


            clsZaribPishnahadiPaymanKar? zaribPishnahadiPaymanKar =
                await _context.ZaribPishnahadiPaymanKars.Where(x => x.BarAvordUserId == request.BarAvordUserId && x.CompanyId == CompanyId).FirstOrDefaultAsync();

            decimal Zarib = 0;
            if (zaribPishnahadiPaymanKar != null)
            {
                if (SumBaravordFaslBaZaribTajhiz != 0)
                {
                    Zarib = txtValue / SumBaravordFaslBaZaribTajhiz;
                    _context.Entry(zaribPishnahadiPaymanKar).CurrentValues.SetValues(new
                    {
                        PishnahadPaymanKarTajhiz = txtValue,
                        ZaribJozTajhiz = Zarib
                    });

                    await _context.SaveChangesAsync();
                }
                else
                    return new JsonResult("NOK");
            }
            else
                return new JsonResult("NOK");

            return new JsonResult("OK_" + Zarib);
        }
        else
            return new JsonResult("NOK");

    }

    private async Task<Guid?> ResolveProposalCompanyIdAsync(Guid barAvordUserId, string? selectedContractorUserId)
    {
        if (User.IsInRole("Peymankar"))
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return null;

            return await _context.UserDetails
                .Where(x => x.UserId == currentUser.Id)
                .Select(x => x.CompanyId)
                .FirstOrDefaultAsync();
        }

        if (!User.IsInRole("Karfarma") || string.IsNullOrWhiteSpace(selectedContractorUserId))
            return null;

        var projection = await _context.BarAvordProjectionWorkFlows
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BarAvordUserId == barAvordUserId &&
                                      !x.IsComplete && x.IsDeleted != true &&
                                      x.proccesType == ProccesType.PishnahadGhaimat);
        if (projection == null) return null;

        var instance = await _context.WorkflowInstances
            .AsNoTracking()
            .Where(x => x.EntityId == barAvordUserId &&
                        x.EntityType == nameof(clsBaravordUser) &&
                        x.Workflow.proccesType == projection.proccesType &&
                        x.IsDeleted != true)
            .OrderByDescending(x => x.InsertDateTime)
            .FirstOrDefaultAsync();
        if (instance == null) return null;

        var referralStepId = await _context.WorkflowSteps
            .AsNoTracking()
            .Where(x => x.WorkflowId == instance.WorkflowId && x.IsDeleted != true)
            .OrderBy(x => x.Order)
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        if (referralStepId == null) return null;

        var isAssignedContractor = await _context.WorkflowAssignments
            .AsNoTracking()
            .AnyAsync(x => x.WorkflowInstanceId == instance.ID &&
                           x.WorkflowStepId == referralStepId.Value &&
                           x.UserId == selectedContractorUserId &&
                           x.IsDeleted != true);
        if (!isAssignedContractor) return null;

        return await _context.UserDetails
            .Where(x => x.UserId == selectedContractorUserId)
            .Select(x => x.CompanyId)
            .FirstOrDefaultAsync();
    }

    [HttpPost]
    public async Task<JsonResult> GetFosoulPishnahadGhaymat([FromBody] GetFosoulInputDto request)
    {
        if (!User.IsInRole("Karfarma") && !User.IsInRole("Peymankar"))
            return new JsonResult(Array.Empty<ZaribPishnahadiPaymanKarDto>());

        Guid? companyId = await ResolveProposalCompanyIdAsync(
            request.BarAvordUserId, request.PaymankarUserId);
        if (companyId == null)
            return new JsonResult(Array.Empty<ZaribPishnahadiPaymanKarDto>());

        var items = await _context.ZaribPishnahadiPaymanKarFosouls
            .AsNoTracking()
            .Where(x => x.ZaribPishnahadiPaymanKar.BarAvordUserId == request.BarAvordUserId &&
                        x.ZaribPishnahadiPaymanKar.CompanyId == companyId &&
                        x.NoeFBId == request.NoeFBId &&
                        x.Code != "99")
            .OrderBy(x => x.Code)
            .Select(x => new
            {
                x.ID,
                x.BaravordFasl,
                x.BaravordFaslBaZarib,
                x.Code,
                x.PishnahadPaymanKar,
                x.Title,
                x.ZaribJoz
            })
            .ToListAsync();

        var result = items.Select((x, index) => new ZaribPishnahadiPaymanKarDto
        {
            Radif = index + 1,
            ID = x.ID,
            BaravordFasl = x.BaravordFasl,
            BaravordFaslBaZarib = x.BaravordFaslBaZarib,
            Code = x.Code,
            PishnahadPaymanKar = x.PishnahadPaymanKar,
            Title = x.Title,
            ZaribJoz = x.ZaribJoz
        }).ToList();

        return new JsonResult(result);
    }


    [HttpPost]
    public async Task<List<SelectedContractorDto>>
        GetSelectedContractorsForPGh([FromBody]  RequestSelectedContractorDto request)
    {
        if (!User.IsInRole("Karfarma"))
            return new List<SelectedContractorDto>();

        Guid barAvordId = request.barAvordId;
        // 1. پیدا کردن Projection جاری برآورد
        var projection = await _context.BarAvordProjectionWorkFlows
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.BarAvordUserId == barAvordId &&
                !x.IsComplete &&
                x.IsDeleted != true);

        if (projection == null ||
            projection.proccesType != ProccesType.PishnahadGhaimat)
        {
            return new List<SelectedContractorDto>();
        }

        // 2. پیدا کردن اجرای گردش متناظر با Projection جاری
        var instance = await _context.WorkflowInstances
            .AsNoTracking()
            .Where(x =>
                x.EntityId == barAvordId &&
                x.EntityType == nameof(clsBaravordUser) &&
                x.Workflow.proccesType == projection.proccesType &&
                x.IsDeleted != true)
            .OrderByDescending(x => x.InsertDateTime)
            .FirstOrDefaultAsync();

        if (instance == null)
            return new List<SelectedContractorDto>();

        // 3. پیدا کردن مرحله ارجاع پیمانکار
        // در گردش پیشنهاد قیمت، این مرحله اولین مرحله گردش است.
        var referralStep = await _context.WorkflowSteps
            .AsNoTracking()
            .Where(x =>
                x.WorkflowId == instance.WorkflowId &&
                x.IsDeleted != true)
            .OrderBy(x => x.Order)
            .Select(x => new
            {
                x.ID,
                x.NeedSelectReceiver
            })
            .FirstOrDefaultAsync();

        if (referralStep == null || !referralStep.NeedSelectReceiver)
            return new List<SelectedContractorDto>();

        // 4. دریافت پیمانکارهایی که واقعاً انتخاب و ارجاع شده‌اند
        var contractors = await _context.WorkflowAssignments
            .AsNoTracking()
            .Where(x =>
                x.WorkflowInstanceId == instance.ID &&
                x.WorkflowStepId == referralStep.ID &&
                x.IsDeleted != true)
            .Select(x => new SelectedContractorDto
            {
                UserId = x.UserId,
                FullName = x.User.FullName,

                CompanyName =
                    x.User.UserDetail != null &&
                    x.User.UserDetail.Company != null
                        ? x.User.UserDetail.Company.CompanyName
                        : ""
            })
            .Distinct()
            .ToListAsync();

        return contractors;
    }



    [HttpPost]
    public async Task<JsonResult> GetSumAllFBPishnahadGhaymat([FromBody] GetSumAllFBPishnahadGhaymatDto request)
    {
        Guid BarAvordUserId = request.BarAvordUserId;

        int Year = request.Year;

        clsBaravordUser? baravordUser = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == BarAvordUserId);
        List<ResultSumAllFBPishnahadGhaymatDto> resultSumAllFBPishnahadGhaymats = new List<ResultSumAllFBPishnahadGhaymatDto>();

        if (baravordUser != null)
        {
            Guid? CompanyId = Guid.Parse("7D9BD20C-6FD3-458C-0B05-08DE745B0EBA");
            if (baravordUser.Type != NoeBarAvord.BarAvord)
            {

                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    CompanyId = _context.UserDetails.First(x => x.UserId == user.Id).CompanyId;
                }
            }

            string[] NoeFBs = baravordUser.NoeFBs.Split(',');
            foreach (var NoeFB in NoeFBs)
            {
                string FBTitle = "";

                NoeFehrestBaha NoeFBId = (NoeFehrestBaha)int.Parse(NoeFB);
                switch (NoeFBId)
                {
                    case NoeFehrestBaha.RahDari:
                        {
                            FBTitle = "راهداری";
                            break;
                        }

                    case NoeFehrestBaha.RahoBand:
                        {
                            FBTitle = "راه،راه‌آهن و باند فرودگاه";
                            break;
                        }
                    default:
                        break;
                }


                List<ZaribPishnahadiPaymanKarDto> zaribPishnahadiPaymanKars = _context.ZaribPishnahadiPaymanKarFosouls
                    .Include(x => x.ZaribPishnahadiPaymanKar).Where(x => x.ZaribPishnahadiPaymanKar.BarAvordUserId == BarAvordUserId && x.NoeFBId == NoeFBId && x.ZaribPishnahadiPaymanKar.CompanyId == CompanyId && x.Code != "99")
                    .Select(x => new ZaribPishnahadiPaymanKarDto
                    {
                        ID = x.ZaribPishnahadiPaymanKar.ID,
                        BaravordFasl = x.BaravordFasl,
                        BaravordFaslBaZarib = x.BaravordFaslBaZarib,
                        Code = x.Code,
                        PishnahadPaymanKar = x.PishnahadPaymanKar,
                        Title = x.Title,
                        ZaribJoz = x.ZaribJoz
                    }).ToList();


                decimal SumBaravordFaslWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.BaravordFasl);
                decimal SumBaravordFaslBaZaribWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.BaravordFaslBaZarib);
                decimal? SumPishnahadPaymanKarWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.PishnahadPaymanKar);
                decimal? SumZaribJozWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.ZaribJoz);

                if (SumBaravordFaslBaZaribWithoutTajhiz != 0)
                {
                    ResultSumAllFBPishnahadGhaymatDto SumAllFBPishnahadGhaymat = new ResultSumAllFBPishnahadGhaymatDto
                    {
                        NoeFB = NoeFBId,
                        FBTitle = FBTitle,

                        SumBaravordFaslWithoutTajhiz = SumBaravordFaslWithoutTajhiz,
                        SumBaravordFaslBaZaribWithoutTajhiz = SumBaravordFaslBaZaribWithoutTajhiz,
                        SumPishnahadPaymanKarWithoutTajhiz = SumPishnahadPaymanKarWithoutTajhiz,
                        SumZaribJozWithoutTajhiz = SumPishnahadPaymanKarWithoutTajhiz / SumBaravordFaslBaZaribWithoutTajhiz
                    };

                    resultSumAllFBPishnahadGhaymats.Add(SumAllFBPishnahadGhaymat);
                }
            }

        }

        return new JsonResult(resultSumAllFBPishnahadGhaymats);

    }


    [HttpPost]
    public async Task<JsonResult> GetSumAllWithTajhiz([FromBody] GetSumAllFBPishnahadGhaymatDto request)
    {
        Guid BarAvordUserId = request.BarAvordUserId;

        int Year = request.Year;

        ResultSumAllFBWithTajhizDto resultSumAllWithTajhiz = new ResultSumAllFBWithTajhizDto();
        clsBaravordUser? baravordUser = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == BarAvordUserId);
        if (baravordUser != null)
        {
            Guid? CompanyId = Guid.Parse("7D9BD20C-6FD3-458C-0B05-08DE745B0EBA");
            if (baravordUser.Type != NoeBarAvord.BarAvord)
            {

                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    CompanyId = _context.UserDetails.First(x => x.UserId == user.Id).CompanyId;
                }
            }

            List<ZaribPishnahadiPaymanKarDto> zaribPishnahadiPaymanKars = _context.ZaribPishnahadiPaymanKarFosouls
                .Include(x => x.ZaribPishnahadiPaymanKar).Where(x => x.ZaribPishnahadiPaymanKar.BarAvordUserId == BarAvordUserId && x.ZaribPishnahadiPaymanKar.CompanyId == CompanyId && x.Code != "99")
                .Select(x => new ZaribPishnahadiPaymanKarDto
                {
                    ID = x.ZaribPishnahadiPaymanKar.ID,
                    BaravordFasl = x.BaravordFasl,
                    BaravordFaslBaZarib = x.BaravordFaslBaZarib,
                    Code = x.Code,
                    PishnahadPaymanKar = x.PishnahadPaymanKar,
                    Title = x.Title,
                    ZaribJoz = x.ZaribJoz
                }).ToList();



            decimal SumBaravordFaslWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.BaravordFasl);
            decimal SumBaravordFaslBaZaribWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.BaravordFaslBaZarib);
            decimal? SumPishnahadPaymanKarWithoutTajhiz = zaribPishnahadiPaymanKars.Where(x => x.Code != "99").Sum(x => x.PishnahadPaymanKar);

            ResultSumTajhizKargahDto ResultSumTajhizKargah = await fnGetSumTajhizKargah(request);

            decimal SumBaravordFaslTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.BaravordFasl);
            decimal SumBaravordFaslBaZaribTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.BaravordFaslBaZarib);
            decimal? SumPishnahadPaymanKarTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.PishnahadPaymanKar);
            decimal? SumZaribJozTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.ZaribJoz);

            decimal dSumAll = SumBaravordFaslBaZaribTajhiz + SumBaravordFaslBaZaribWithoutTajhiz;
            resultSumAllWithTajhiz.SumBaravordFaslTajhiz = SumBaravordFaslTajhiz + SumBaravordFaslWithoutTajhiz;

            resultSumAllWithTajhiz.SumBaravordFaslBaZaribTajhiz = dSumAll;

            decimal? dPishnahadPaymanKarTajhiz = 0;
            if (ResultSumTajhizKargah.zaribPishnahadiPaymanKar != null)
            {
                dPishnahadPaymanKarTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKar.PishnahadPaymanKarTajhiz;
            }

            decimal? dSumAllPishnahadPaymanKar = SumPishnahadPaymanKarWithoutTajhiz + (dPishnahadPaymanKarTajhiz == null ? 0 : dPishnahadPaymanKarTajhiz.Value);

            if (dSumAllPishnahadPaymanKar != null)
            {
                resultSumAllWithTajhiz.SumPishnahadPaymanKarTajhiz = dSumAllPishnahadPaymanKar;
                resultSumAllWithTajhiz.SumZaribJozTajhiz = dSumAll == 0 ? 0 : dSumAllPishnahadPaymanKar / dSumAll;
            }

            return new JsonResult(resultSumAllWithTajhiz);
        }
        else
            return new JsonResult(null);
    }

    public async Task<ResultSumTajhizKargahDto> fnGetSumTajhizKargah(GetSumAllFBPishnahadGhaymatDto request)
    {
        Guid BarAvordUserId = request.BarAvordUserId;

        int Year = request.Year;

        ResultSumTajhizKargahDto resultSumTajhizKargah = new ResultSumTajhizKargahDto();

        clsBaravordUser? baravordUser = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == BarAvordUserId);
        if (baravordUser != null)
        {
            Guid? CompanyId = Guid.Parse("7D9BD20C-6FD3-458C-0B05-08DE745B0EBA");
            if (baravordUser.Type != NoeBarAvord.BarAvord)
            {

                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    CompanyId = _context.UserDetails.First(x => x.UserId == user.Id).CompanyId;
                }
            }


            List<ZaribPishnahadiPaymanKarDto> zaribPishnahadiPaymanKars = _context.ZaribPishnahadiPaymanKarFosouls
                .Include(x => x.ZaribPishnahadiPaymanKar).Where(x => x.ZaribPishnahadiPaymanKar.BarAvordUserId == BarAvordUserId && x.ZaribPishnahadiPaymanKar.CompanyId == CompanyId && x.Code == "99")
                .Select(x => new ZaribPishnahadiPaymanKarDto
                {
                    ID = x.ZaribPishnahadiPaymanKar.ID,
                    BaravordFasl = x.BaravordFasl,
                    BaravordFaslBaZarib = x.BaravordFaslBaZarib,
                    Code = x.Code,
                    PishnahadPaymanKar = x.PishnahadPaymanKar,
                    Title = x.Title,
                    ZaribJoz = x.ZaribJoz
                }).ToList();

            resultSumTajhizKargah.zaribPishnahadiPaymanKars = zaribPishnahadiPaymanKars;

            clsZaribPishnahadiPaymanKar? zaribPishnahadiPaymanKar = _context.ZaribPishnahadiPaymanKars.FirstOrDefault(x => x.BarAvordUserId == BarAvordUserId && x.CompanyId == CompanyId);

            resultSumTajhizKargah.zaribPishnahadiPaymanKar = zaribPishnahadiPaymanKar;
            return resultSumTajhizKargah;
        }
        else
        {
            return new ResultSumTajhizKargahDto();
        }
    }

    [HttpPost]
    public async Task<JsonResult> GetSumTajhizKargah([FromBody] GetSumAllFBPishnahadGhaymatDto request)
    {
        Guid BarAvordUserId = request.BarAvordUserId;

        int Year = request.Year;

        clsBaravordUser? baravordUser = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == BarAvordUserId);
        if (baravordUser != null)
        {


            Guid? CompanyId = Guid.Parse("7D9BD20C-6FD3-458C-0B05-08DE745B0EBA");
            if (baravordUser.Type != NoeBarAvord.BarAvord)
            {

                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    CompanyId = _context.UserDetails.First(x => x.UserId == user.Id).CompanyId;
                }
            }

            ResultSumTajhizKargahDto ResultSumTajhizKargah = await fnGetSumTajhizKargah(request);

            decimal SumBaravordFaslTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.BaravordFasl);
            decimal SumBaravordFaslBaZaribTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.BaravordFaslBaZarib);
            decimal? SumPishnahadPaymanKarTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.PishnahadPaymanKar);
            decimal? SumZaribJozTajhiz = ResultSumTajhizKargah.zaribPishnahadiPaymanKars.Sum(x => x.ZaribJoz);

            var FBTajhiz = new
            {
                SumBaravordFaslTajhiz,
                SumBaravordFaslBaZaribTajhiz,
                SumPishnahadPaymanKarTajhiz,
                SumZaribJozTajhiz
            };

            clsZaribPishnahadiPaymanKar? zaribPishnahadiPaymanKar = ResultSumTajhizKargah.zaribPishnahadiPaymanKar;

            if (zaribPishnahadiPaymanKar != null)
            {
                var PishnahadTajhiz = new
                {
                    zaribPishnahadiPaymanKar.ZaribJozTajhiz,
                    zaribPishnahadiPaymanKar.PishnahadPaymanKarTajhiz
                };

                var result = new
                {
                    FBTajhiz = FBTajhiz,
                    PishnahadTajhiz = PishnahadTajhiz
                };

                return new JsonResult(result);
            }
            else
                return new JsonResult("NOK");

        }
        else
            return new JsonResult("NOK");
    }

    [HttpPost]
    public async Task<JsonResult> GetZarayebForPaymanKar([FromBody] GetZarayebForPaymanKarDto request)
    {
        Guid BarAvordId = request.BarAvordId;


        clsBaravordUser? baravordUser = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == BarAvordId);
        if (baravordUser != null)
        {
            clsBaravordUser? baravordUserParent = await _context.BaravordUsers.FirstOrDefaultAsync(x => x.ID == baravordUser.ParentId);

            if (baravordUserParent != null)
            {

                string[] NoeFBIds = baravordUserParent.NoeFBs.Split(",");
                decimal zaribBalaSari = 0;
                decimal zaribManteghe = 0;

                List<ResultGetZarayebForPaymanKarDto> lstGetZarayebForPaymanKar = new List<ResultGetZarayebForPaymanKarDto>();
                foreach (var NoeFB in NoeFBIds)
                {
                    NoeFehrestBaha NoeFBId = (NoeFehrestBaha)int.Parse(NoeFB);
                    RequestGetZarayebDto requestGetZarayeb = new RequestGetZarayebDto
                    {
                        BarAvordId = baravordUserParent.ID,
                        NoeFBId = NoeFBId,
                        Year = baravordUserParent.Year
                    };

                    string strNoeFBTitle = "";

                    switch (NoeFBId)
                    {
                        case NoeFehrestBaha.RahDari:
                            {
                                strNoeFBTitle = "راهداری";
                                break;
                            }

                        case NoeFehrestBaha.RahoBand:
                            {
                                strNoeFBTitle = "راه، راه‌آهن، باند فرودگاه";
                                break;
                            }

                        default:
                            break;
                    }

                    ResultGetZarayebDto result = RizMetreCommon.GetZarayeb(requestGetZarayeb, _context);

                    zaribBalaSari = result.zaribBalaSari != null ? result.zaribBalaSari.Value : 1;
                    zaribManteghe = result.zaribManteghe != null ? result.zaribManteghe.Value : 1;

                    lstGetZarayebForPaymanKar.Add(new ResultGetZarayebForPaymanKarDto
                    {
                        Title = strNoeFBTitle,
                        ZaribBalaSari = zaribBalaSari,
                        ZaribManteghe = zaribManteghe,
                    });
                }

                return new JsonResult(lstGetZarayebForPaymanKar);
            }
            else
                return new JsonResult(null);
        }
        else
            return new JsonResult(null);
    }
}
