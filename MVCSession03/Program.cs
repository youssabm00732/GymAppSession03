using GymSystem.DAL.Contexts;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MVCSession03
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            #region Dependancy Injection 
            // to make object from class inside certin interface 
            //builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // to make object from Context 
            builder.Services.AddDbContext<GymDbContext>(Options => 
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();

            #region Modles Configuration & Migration & AppSettings 

            #region Problem 
            /*
                 Lw 3ndy Kza DataBase btklm Nfs al System Bta3k 
                 msln 3ndk fel Development enviroment -> Database , in satatging enviroment ->  onther data base -> Proudaction enviroment -> onther database 

                 anta 3ayz t8ir ben al Databases de w anta 3la al Publish (on server) .. 
                 ht7tag t8ir fel (Connection string) .. l2n da aly by5lik t connect 3la al database bta3tk asln 

                 wel Connection string da mktob gwa Class al Context intrenally 
                 fa lw 3ayz t8ir al Connection string -> ht8iro gwa al Context da w t3ml RePublish .. fa lw 3ndk kza database .. ht3ml al mwdo3 da kza mra
                */
            #endregion

            #region How to solve it 
            /*
              al 7l anna na5od al Connection string da bra al Class Context .. bdl ma yb2a internal yb2a External 
              = b7oto fel appsettings.json file (al 5as bel External Configurations bta3t kol al services)
              bktb gwah : 

              step 1 :
            "ConnectionStrings": {
            "DefaultConnection": "Server =. ;database=GymDb03 ;trusted_Connection=true ;trustServerCertificate=true"
             }
                DefaultConnection -> y3ne awl connection 3nde fel system asmo kda 
                ConnectionStrings -> momken adif Kza Connection string 34an aklm kza database 3la 7sb al Enviroment aly ana feha bklm anhe Database

            step2 : 
            bms7 al OnConfig() aly gwaha al Connection string gwa al Context file 

            note : al Json file w2t al Runtime byfdl Json fa de miza any momken aft7o a3dl feh 3ltol aly ana 3yzo 
            lakn lma kont bktb al Connection string internally gwa al Context .. fa al Context file da (.DLL (01101) )
            fa 34an kont lw 3ayz a3dl kont bms7 al Connection al adim w dif al gdid w a3ml Re-publish 
             */
            #endregion

            #region Another Problem 
            /*
              al Context bytlob mne Options w2t ma yygy y4t8l : 

               //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
                 //{
                      //    optionsBuilder.UseSqlServer("Server =. ;database=GymDb03 ;trusted_Connection=true ;trustServerCertificate=true");
                  //}

                tb hwa amta al Context by4t8l ?? = lma al Repository y4t8l .. w amta al repo by4t8l ?? = lma al Controller y4t8l .. w amta al Controller y4t8l ?? = lma al Browser bytlop 
               
                fa al Repo gwah al Constractor bta3o bytlop object mn no3 DbContext bel Dependancy injection 
                hyro7 l file al Context hyla2i an : 
                al Ctor of Context() 
                    {

                    }
             ctor fady l2ne 3mlt comment 5las ll OnConfigring() .. fa al Context 3ayz obtions 34an myb2a4 fady wlakn 7alyn hwa Ctor fady 
             wbeltaly m4 hyt72n gwa al Rebo Ctor wel selsla htboz !! 
               
             */
            #endregion

            #region How to solve the Context Problem 
            /*
              m4 al Ctor bta3 al Context fady ?? -> 5las anta 5leh gwah options 8sb 3no 34an myb2a4 fady : 
              
               step 1 : 
                 public GymDbContext(DbContextOptions<GymDbContext> options):base(options)
                  {
            
                  }
                  kda anta agbrt an al context must ano ya5od options 34an myb2a4 fday 
                  bs lw get t run = m4 hy4t8l .. l2n must t5li al Context yt72n gwah object mn no3 Options 

               step 2 : 
               bra fel Dependancty injection Container feh al function bta3t al Context de bta5od mne 
               delegate mn no3 Options => w t7ot fhea al options aly anta 3yzha .. kda : 

                builder.Services.AddDbContext<GymDbContext>(Options => 
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

             Eh Aly 7sl : 
             - h3ml Options ll Context bta3y l2no Ctor fady .. fa h3ml kda mn al Dependancy injection container aly fel main 
             - al options hwa any abasy Connection string .. 
             - fa al Connection string mwgod fel appsettings.json .. w 3an awslo lazem mn (configuration class) : 
               builder.Configuration.GetConnectionString -> kda ana wslt ll appsettings.json 
               DefaultConnection -> asm al Connection string bta3o 

             - kda al Dependancy injection Container hyb3t al options (Connection string) y72no gwa al Ctor al fady bta3 al Context 
               fa myb2a4 fady .. fa al Repo Ctor ytlob object mn al Context yla2i gwah al Connection string ll database 
               s3tha al slsla tkml 3ady bdon m4akl.. 

                 step 3 : 
              - b3d ma 3mlt al models 
              - 3mlt al Configurations 
              - 7tet al Connection string gwa al Appsettings.json W MS7T al ONConfiguring() .. b2a al Context ctor fady w de mo4kla 
              - 72nt ctor of Context bel options (Connection string) using DI Container 
              - add migration to -> GymSystem.DAL layer (m4 ay layer)
              - update database

              note : ana lma 5let al Connection string bra al Context ana b2a 3ndy flexabilty any aklm kza database bkza connection string 
                     w aklmhom brdo 7sb ana al enviroment bta3te eh hklm anhe database 
             */
            #endregion

            #endregion

            #region Member Repository 
            /*
              Kol Model Byt3mlo Repo Class 5as beh + interface leh IMemberRepository 
              
             - fa ana get 3mlt gwa al Inteface folder -> IMemberRepository 
              34an yb2a feh al 5 functions (CRUD) bel Segniture bta3thom 
              (homa homa aly fel IPlanRepository)
             
             - 3mlt Class Repo -> MemberRepository : IMemberRepository 
               5leto yklm al Context bel Dependancy Injection gwa al Ctor bta3o 
               w3mlt gwah al Implemntation bto3 al 5 functions 
              (homa homa nfs al Implemntation fel PlanRepository)

             fa ana kda la7zt mo4kla : 
             an ana bkrr nfs al Code fel Implemntation .. kol mra hwa hwa nfs al code bs with diff type .. mra for plan w mra for member
             fa al 7l anna n3ml Generic Repository .. a3ml feh implemntation ll 5 function mra wa7da w yb2o Generic 
             wbd2 ast5dmhom 7sb al type bta3e 
             */
            #endregion

            #region Generic Repository 
            /*
              Benfits : 
              - hktb al Implemntation mra wa7da bs - fa lw tl3le error hb2a 3arf hwa fen 
              
              step 1 => bdl ma b3ml IMemberRepository , IPlanRepository = H3ml Generic Interface feh al 5 functios<T>
              step 2 => fel Class folder -> h3ml GenericRepository -> gwah h implemnt al 5 generic functions aly gwa al IGenericRepository dol .. kda ana 3mlt implemntation generic brdo mra wa7da .. w lma ast3ml al generic implemnt aly gwa al Class da h8ir al Type bs
              w 34an a3ml Implemntation .. lazem aklm al Context .. fa bel Dependancy Injection htlob object 5arge mn no3 Cotext gwa al Ctor bta3 al GenericRepository Class .. w4t8l Implwmntation 3ady
             
              step 3 => dlw2t m4 h4t8l bel PlanRepository wla bel MemberRepository 
                        tb anta ast3mlt al repo fen ?? = fel PlanController 
              kda : 
               private readonly IPlanRepository planRepository;
              public PlanController(IPlanRepository _planRepository)
             {
                 planRepository = _planRepository;
             }

             hyb2a kda : 
             
               private readonly IGenericRepository<Plan> planRepository;
                public PlanController(IGenericRepository<Plan> _planRepository)
        {
            planRepository = _planRepository;
        }
    
            step 4 => fel main program in Debendancy Injection Container : 
             builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            da interface mo7dd byrg3 class mo7dd .. fa kda lw mt8ir4 da fa 
            al Ctor bta3 al Controller m4 hyst2bl object mn 7aga Generic 

             fa h8irha fel Dependancy Injection Container l : 

              builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
             */

            #region Generic Repository DisAdvantage 
            /*
              anha bt7dd al Type w2t al RunTime 
               fa anta msbt al Queries .. 3ndk 5 queires generic 
               m4 ht3rf msln t3ml select l two Cols .. l2no bbsata m4 3arf lsa hwa al Two Cols dol bto3 ahne model 
               fa lazem t3ml Query m5sos t select beha two Cols 

               kman lma t4t8l 3la navigational Property (aly rabta ben al models b relation) .. m4 ht3rf 
               l2no brdo my3rf4 anta 48al 3la anhe models 

              tb 7l al mo4kla de eh ? 
              = any a3ml Spacific Repository ll model aly feh Queries zyada 3n aly fel Generic 

              y3ne fel Generic .. ana 3ndy 5 Functions Generic (CRUD) l2n kol al Models btst5dmhom 
              tb l2it an feh model byst5dm Queries zyada 3n al 5 functions dol ?? 
              a3mlo spacefic repo ll model da m5sos (wel repo da ykon feh al queris bta3t al Generic Repo + al Queries al zyada bta3to)

              fa ana 5let al MemberRepository hwa al Spesific Repository : 
              - 5leto ywrs mn al Generic Interface + al spacific interface bta3o 
                   public class MemberRepository : GenericRepository<Member> , IMemberRepository
                fa al 7aga al Generic (al Common ben kol al Models) -> GenericRepository<Member> 
                wel 7gat al Special (spechial queries) ->  IMemberRepository .. a3mlha signature w a3mlha implemnt fel MemberRepository Class b2a

              fel Ctor hbasy al Ctor ll Pratent 34an my3ml4 error -> base() : 

               private readonly GymDbContext dbContext;
               public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
           this.dbContext = dbContext;
        }

            wkda momken ams7 al Funcitons aly gwa al member (CRUD) l2nha kda kda Generic .. fa m3mloha Implemntation mra wa7da bs fel GenericRepository

            a5r 7aga : 
            kda anta Pra b5sos al Member model htt3aml m3 (IMemberRepository , MemberRepository) 
            m4 m3 al GenericRepository and IGenericRepository zy b2it al Modles aly 3ndk 

            fa al Controller (PlanController) httklm m3 al IMemberReopsitory 
            htla2i mdek Errors fel GetAll() or GetById() 
            l2n al IMemberRepository = m3ndo4 al Signature de .. bs 3nd al Generic Interface (IGenericRepository)
            fa h5li al IMemberRebository : IGenericRepo 
            kda : 
             - public interface IMemberRepository : IGenericRepository<Member>
            hla2i al Mo4kla de fel PlanController ta7lt 
              
             */
            #endregion

            #region Summary 
            /*
              - ana 3ndy Spacific Repo 3mlto 34an 3andy new Queries 
                fa 3mltlo al Interface bta3o -> IPlanRepository 
              - h5li al Interface da ywrs mn al Generic interface -> IGenericRepository ..(whms7 al CRUD signiture al 5asa bel Plan Interface l2nha 3nd al generic interface)
            wkda 5lsna mn al interface bta3 al Model 
            =============================================================================================================
            negy ll Class aly by implemnt al interface da -> PlanRepository 
            - h5leh ywrs mn al GenericRepository Class (aly feh al Implemntation bta3 al CRUD gahez bs generic)
            public class PlanRepository : GenericRepository<Plan>, IPlanRepository

            - hzbt al Ctor 34an al error -> hbase ll base al Context bta3e 
              private GymDbContext dbContext;
              public PlanRepository(GymDbContext _dbContext):base(_dbContext)
        {
            dbContext = _dbContext;
        }

            - 4el al Functions b2a l2nha kda kda implemnted fel GenericRepository 
            =============================================================================================================

            fel a5r ana bst5dm al 7war da fel 4o8l azay ? 
            = fel 3ady b4t8l Generic 3la al 5 functions bto3 al CRUD 
              wfel main gwa al Dependancy Injection Container b3ml Object generic abasih fel Ctor bta3 al Controller (Plan Controller) w5las

            lakn lw a7tgt Spasific repos b3mlo bel tri2a aly 4r7tha 
            wbage fel main gwa al Dependancy Injection Container -> //builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            b3ml object ma5sos mn al Model da w abasih fel Ctor bta3 al Controller 
             */
            #endregion

            #endregion

            #region BLL Layer 
            /*
              Bulding Member Module .. 
            h3ml MemberController whyb2a gwah -> 7 Actions 

           1 - awl 7aga ana bdifha fel BLL -> Services folder 
            w da hykon feh kol al Logic bta3 al System .. y3ne msln lw h add member 
            -> 3ndk fel Reposatory by add update delete getall getallById .. kol de Queries 3ady 
               lakn lw 3ayz a add member with Health record ? 
               ah da logic -> fa yt3ml fel service layer m4 fel Repsitory layer .. 34an mn5lt4 
            yb2a ay logic fel system -> BLL -> Services folder
            lakn al Repositores -> is a Factory of Queries aly bttb2 3la al Models aly 3nde (CRUD opertations on modules)

            Real Example : 
            3ayz a get Members with their plan bta3to 
            fa ana fel Service layer -> hklm al Repository layer 34an a get Members 
            w hklmha tany 34an a get Plan 
            w admohom 3la b3d fel a5r 
            y3ne al Service Layer tklm al Repository 34an tgib al Data aly ht3ml 3leha Logic Mnha 

            msln tany : 
            btrf3 sora -> fa al paht bta3ha yt5zn fel Database .. wel sora nfsha tt5zn fel WWWroot .. mfe4 8ir al service aly t3ml kda

            2 - Add Class Folder inside Services Folder -> MemberServices
            3 - Add Interface Folder inside Services Folder -> IMemberServices 
            4 - MemberServices : IMemberServices

            note : 3mlt interface w class folders 34an nfs al fkra aly kont 3amlha fel DAL -> an al interfce for an kza Class y implemnto 
            note : mfe4 Generic Services zy mkan fel Repository 
                   w da l2n mfe4 servecis sabta ben al Models .. bs b diff type .. l2 
                   hna kol modle 3ndo services mo5tlfa 3n b3dha 
             */
            #endregion

            #region VeiwModels
            /*
              Uses of Services : 
              
             - bt3rd al 7gat aly anta 3ayzha bs fel Veiw bta3k (Show What I Want)
               y3ne 
               3ndk Model asmo member gwah (Id , Name , Email , Photo .. ) fa anta fel Veiw 
               m4 3ayz t3rd kol al Cols de .. ana m7tag fel veiw da al (ID , NAME , PHOTO) bs .. m4 m7tag al Email f7aga 
               fa bdl ma a7ml kol al Data w da yb2a Wast of Sources .. l2 
               al services btsa3dne an yb2a 3nde al Cols aly m7tgaha al Page (Veiw) mne w bs .. m4 kol al Cols (data)
               
               = f2alk ana bdl ma ab3t ll Veiw al Model kolo bta3 al DataBase b kol al Data .. l2 ana hb3t ModelVeiw ll View bta3e
                 y3ne b3ml Class .. al Class da model 34an al Veiw (y3ne fel al porpertes aly m7taga tt3rd fel Veiw bta3e mn 8ir zyada fel Data)
               
            tb eh al Flow : 
            f7alt lw al Veiw hy Get Data -> fa ana agib mn al Database al Model -> w a3ml ll model da map to VeiwModel Class
            a3ml mno object -> ab3t al Object da ll Client

            tb al Client post data ? 
            = yb3tle VeiwModel -> wna a7wl al Veiwmodel da l model w inject al Data bta3to fel DataBase

             a7na hn3ml eh ll Members ?? 
             = hn3ml 4 VeiwModels 
               One for Update() inside Member Controller
               One for Create() inside Member Controller 
               One For Details() insiide Member Controller 
               One For HealthRecord() insiide Member Controller 
            (kol al VeiwModles dol hyklmo Model al Member 3ndy bs hya5do al Cols aly homa 3ayzenha 3la 7sb eh aly hyt3rd f kol veiw mnhom)

            Steps in BLL : 
            5 - Create VeiwModles Folder 
            6 - inside VeiwModles Folder -> MemberVeiwModels 
            7 - Create al 4 classes aly 3mlthom inside MemberVeiwModles -> Copy paste gahzen 
            (kda na2s for Index() and Details() bs)
             */

            #region Benefits of VeiwModles 
            /*
              by2ll Al Attacks 3la al Failds bta3tk 
              tight Coupling -> lw 3ndy asm property hya asm Col fel Database .. fa al Veiw model btsa3dne any momken a8ir asm al Col da bel 7aga aly 3ayz a3rdha ll Clinet 
              lw 3ayz a3ml Validations ll Front-end = b7otha fel VeiwModel (Data Annotations)
             */
            #endregion

            #region VeiwModels and IMemerServices
            /*
              Al services aly 3nde fel IMemerServices ht get (tst2bl VeiwModels) 
              and post (return VeiwModels) .. zy ma 4r7t fel flow 
              
               lakn 3mlyt t7wil VeiwModel l model aw al 3ks de ana b3mlha gwa al Service 3nde

            note : ana aly hykon gyle mn al Database model .. fa ana 3ayz afr8 al Model da f ViewModel (bel Cols aly ana 3ayzha)
            wbd2 a3rd b2a fel veiw mn al VeiwModel m4 mn al Model Nfso 

             fa mn dmn al services any a5od mn al Veiwmodel aly ana 3yzo w ab3to ll Controller .. al Controller ywde ll veiw page
             */
            #endregion

            #endregion

            #region Member Services [GetAll - Get Details]
            /*
              1 - hktb al services (al funtions aly 3ayz a implemntha) bt3ate fel interface -> IMemberServices 
              2 - h implemnet al IMemberServices gwa class MemberServices 34an abd2 a7ot al Logic bta3 kol Function 3nde t5os al Member logic 

              tb eh aly hy7sl asln ?
              = al Service Layer dorha ta5od data mn al Controller -> y3ml 3leha Logic w Validations 
                -> yklm al DbContext/Repository -> y7wl ben al Model <-> VeiwModel 
                -> yrg3 ntiga ll Controller .. wel Hdf an Al Controller yb2a 5fif mfho4 8ir ano yst2bl Requests and responses 

             ba2i al 4r7 fel MemberServices 
             */
            #endregion

            #region Member Services [GetHealthRecord - GetToUpdate]
            // 4r7t fel MemberServices 
            #endregion

            #region Member Services [create - update - delete]

            #endregion

        }
    }
}
