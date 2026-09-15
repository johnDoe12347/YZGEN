<?php

namespace App\Providers;
use App\Interfaces\ICategoryRepository;
use App\Repositories\CategoryRepository;
use Illuminate\Support\ServiceProvider;
use App\Interfaces\ICityRepository;
use App\Repositories\CityRepository;
use App\Interfaces\ITownshipRepository;
use App\Repositories\TownshipRepository;
use App\Interfaces\IUserRepository;
use App\Repositories\UserRepository;
use App\Interfaces\IDepartmentRepository;
use App\Repositories\DepartmentRepository;
use App\Interfaces\IRoleRepository;
use App\Repositories\RoleRepository;
use App\Interfaces\IPostRepository;
use App\Repositories\PostRepository;
use App\Interfaces\ITagRepository;
use App\Repositories\TagRepository;
use App\Interfaces\IUserRoleRepository;
use App\Repositories\UserRoleRepository;
use App\Interfaces\IPermissionRepository;
use App\Repositories\PermissionRepository;
use App\Interfaces\IMenuRepository;
use App\Repositories\MenuRepository;
use App\Interfaces\IMenuItemRepository;
use App\Repositories\MenuItemRepository;
use App\Interfaces\ICommentRepository;
use App\Repositories\CommentRepository;
use App\Interfaces\IInquiryRepository;
use App\Repositories\InquiryRepository;
use App\Repositories\DocumentRepository;
use App\Interfaces\IDocumentRepository;
use App\Repositories\BranchRepository;
use App\Interfaces\IBranchRepository;
use App\Interfaces\IPageRepository;
use App\Repositories\PageRepository;
use App\Interfaces\IBannerRepository;
use App\Repositories\BannerRepository;
use App\Interfaces\IRegionStateRepository;
use App\Repositories\RegionStateRepository;
use App\Interfaces\IDistinctRepository;
use App\Repositories\DistinctRepository;
use App\Interfaces\IPermissionRoleRepository;
use App\Repositories\PermissionRoleRepository;
use App\Interfaces\IJobCareerRepository;
use App\Repositories\JobCareerRepository;
use App\Interfaces\IJobApplicantRepository;
use App\Repositories\JobApplicantRepository;
use App\Interfaces\IFormSchemaRepository;
use App\Repositories\FormSchemaRepository;
use App\Interfaces\IFormFieldRepository;
use App\Repositories\FormFieldRepository;
use App\Interfaces\IFormSubmissionRepository;
use App\Repositories\FormSubmissionRepository;
use App\Interfaces\IFormSubmissionAttachmentRepository;
use App\Repositories\FormSubmissionAttachmentRepository;
use App\Interfaces\IFormSubmissionStatusLogRepository;
use App\Repositories\FormSubmissionStatusLogRepository;
use App\Interfaces\IMenuRoleRepository;
use App\Repositories\MenuRoleRepository;
use App\Interfaces\ILookUpRepository;
use App\Repositories\LookUpRepository;
use App\Interfaces\IBenefitRepository;
use App\Repositories\BenefitRepository;
use App\Interfaces\IFaqRepository;
use App\Repositories\FaqRepository;
use App\Interfaces\ILoanCalculatorRuleRepository;
use App\Repositories\LoanCalculatorRuleRepository;
use App\Interfaces\IBodRepository;
use App\Repositories\BodRepository;
use App\Interfaces\IGlobalSearchRepository;
use App\Repositories\GlobalSearchRepository;

class RepositoryServiceProvider extends ServiceProvider
{
    /**
     * Register the interface and its implementation to reference in Controller.
     */
    public function register(): void
    {
        $this->app->bind(ICityRepository::class, CityRepository::class);
        $this->app->bind(ITownshipRepository::class,TownshipRepository::class);
        $this->app->bind(IUserRepository::class,UserRepository::class);
        $this->app->bind(IDepartmentRepository::class,DepartmentRepository::class);
        $this->app->bind(IRoleRepository ::class,RoleRepository::class);
        $this->app->bind(ICategoryRepository::class,CategoryRepository::class);
        $this->app->bind(IPostRepository::class,PostRepository::class);
        $this->app->bind(ITagRepository::class,TagRepository::class);
        $this->app->bind(IUserRoleRepository::class,UserRoleRepository::class);
        $this->app->bind(IPermissionRepository::class, PermissionRepository::class);
        $this->app->bind(IMenuRepository ::class,MenuRepository::class);
        $this->app->bind(IMenuItemRepository::class, MenuItemRepository::class);
        $this->app->bind(ICommentRepository::class,CommentRepository::class);
        $this->app->bind(IInquiryRepository::class,InquiryRepository::class);
        $this->app->bind(IDocumentRepository::class,DocumentRepository::class);
        $this->app->bind(IBranchRepository::class,BranchRepository::class);
        $this->app->bind(IPageRepository::class,PageRepository::class);
        $this->app->bind(IBannerRepository::class,BannerRepository::class);
        $this->app->bind(IRegionStateRepository::class,RegionStateRepository::class);
        $this->app->bind(IDistinctRepository::class,DistinctRepository::class);
        $this->app->bind(IPermissionRoleRepository::class,PermissionRoleRepository::class);
        $this->app->bind(IJobCareerRepository::class,JobCareerRepository::class);
        $this->app->bind(IJobApplicantRepository::class,JobApplicantRepository::class);
        $this->app->bind(IFormSchemaRepository::class,FormSchemaRepository::class);
        $this->app->bind(IFormFieldRepository::class,FormFieldRepository::class);
        $this->app->bind(IFormSubmissionRepository::class,FormSubmissionRepository::class);
        $this->app->bind(IFormSubmissionAttachmentRepository::class,FormSubmissionAttachmentRepository::class);
        $this->app->bind(IFormSubmissionStatusLogRepository::class,FormSubmissionStatusLogRepository::class);
        $this->app->bind(IMenuRoleRepository::class,MenuRoleRepository::class);
        $this->app->bind(ILookUpRepository::class,LookUpRepository::class);
        $this->app->bind(IBenefitRepository::class,BenefitRepository::class);
        $this->app->bind(IFaqRepository::class,FaqRepository::class);
        $this->app->bind(ILoanCalculatorRuleRepository::class,LoanCalculatorRuleRepository::class);
        $this->app->bind(IBodRepository::class,BodRepository::class);
        $this->app->bind(IGlobalSearchRepository::class, GlobalSearchRepository::class);
    }
    /**
     * Bootstrap services.
     */
    public function boot(): void
    {
        //
    }
}
