<?php

use App\Http\Controllers\RoleController;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\CityController;
use App\Http\Controllers\TownshipController;
use App\Http\Controllers\UserPasswordController;
use App\Http\Controllers\AuthController;
use App\Http\Controllers\UserProfileController;
use App\Http\Controllers\DepartmentController;
use App\Http\Controllers\UserController;
use App\Http\Controllers\CategoryController;
use App\Http\Controllers\PostController;
use App\Http\Controllers\TagController;
use App\Http\Controllers\UserRoleController;
use App\Http\Controllers\PermissionController;
use App\Http\Controllers\MenuController;
use App\Http\Controllers\MenuItemController;
use App\Http\Controllers\CommentController;
use App\Http\Controllers\InquiryController;
use App\Http\Controllers\DocumentController;
use App\Http\Controllers\BranchController;
use App\Http\Controllers\PageController;
use App\Http\Controllers\BannerController;
use App\Http\Controllers\RegionStateController;
use App\Http\Controllers\DistinctController;
use App\Http\Controllers\PermissionRoleController;
use App\Http\Controllers\JobCareerController;
use App\Http\Controllers\JobApplicantController;
use App\Http\Controllers\FileUtilityController;
use App\Http\Controllers\FormFieldController;
use App\Http\Controllers\FormSchemaController;
use App\Http\Controllers\FormSubmissionController;
use App\Http\Controllers\FormSubmissionAttachmentController;
use App\Http\Controllers\LookUpController;
use App\Http\Controllers\MenuRoleController;
use App\Http\Controllers\BenefitController;
use App\Http\Controllers\BodController;
use App\Http\Controllers\FaqController;
use App\Http\Controllers\FormSubmissionStatusLogController;
use App\Http\Controllers\LoanCalculatorRuleController;
use App\Http\Controllers\GlobalSearchController;

Route::get('/user', function (Request $request) {
    return $request->user();
})->middleware('auth:sanctum');

// secured apis routes
Route::middleware('auth:sanctum')->group(function () {
    //Role Base Access Control
    Route::get('menu/rbac/user_id/{userId}', [UserRoleController::class, 'menuPermissionRBAC']);
    //User
    Route::put('user/{id}', [UserController::class, 'update']);
    Route::delete('user/{id}', [UserController::class, 'destroy']);
    Route::post('user', [UserController::class, 'store']);
    Route::get('/user', [UserController::class, 'index']);
    Route::get('/user/{id}', [UserController::class, 'show']);
    Route::get('profile', [UserProfileController::class, 'show']);
    Route::put('profile', [UserProfileController::class, 'update']);
    Route::post('change_password', [UserPasswordController::class, 'setNewUserPassword']);
    Route::post('reset_password', [UserPasswordController::class, 'resetPassword']);
    //Category
    Route::get('/category', [CategoryController::class, 'index']);
    Route::get('/category/{id}', [CategoryController::class, 'show']);
    Route::post('category', [CategoryController::class, 'store']);
    Route::put('category/{id}', [CategoryController::class, 'update']);
    Route::delete('category/{id}', [CategoryController::class, 'destroy']);
    //Post
    Route::get('/post', [PostController::class, 'index']);
    Route::get('/post/{id}', [PostController::class, 'show']);
    Route::post('post', [PostController::class, 'store']);
    Route::put('post/{id}', [PostController::class, 'update']);
    Route::delete('post/{id}', [PostController::class, 'destroy']);
    //User Role
    Route::post('user-role', [UserRoleController::class, 'store']);
    Route::delete('user-role/{id}', [UserRoleController::class, 'destroy']);
    Route::put('user-role/{id}', [UserRoleController::class, 'update']);
    Route::get('/user-role', [UserRoleController::class, 'index']);
    Route::get('/user-role/{id}', [UserRoleController::class, 'show']);
    //Department
    Route::get('/department', [DepartmentController::class, 'index']);
    Route::post('/department', [DepartmentController::class, 'store']);
    Route::put('/department/{id}', [DepartmentController::class, 'update']);
    Route::delete('/department/{id}', [DepartmentController::class, 'destroy']);
    Route::get('/department/{id}', [DepartmentController::class, 'show']);
    //Menu
    Route::get('/menu', [MenuController::class, 'index']);
    Route::get('/menu/{id}', [MenuController::class, 'show']); 
    Route::post('/menu', [MenuController::class, 'store']);
    Route::put('/menu/{id}', [MenuController::class, 'update']);
    Route::delete('/menu/{id}', [MenuController::class, 'destroy']);
    //Menu item
    Route::get('/menu-item', [MenuItemController::class, 'index']);
    Route::get('/menu-item/{id}', [MenuItemController::class, 'show']);
    Route::post('/menu-item', [MenuItemController::class, 'store']);
    Route::put('/menu-item/{id}', [MenuItemController::class, 'update']);
    Route::delete('/menu-item/{id}', [MenuItemController::class, 'destroy']);
    //Permission
    Route::post('/permission', [PermissionController::class, 'store']);
    Route::put('/permission/{id}', [PermissionController::class, 'update']);
    Route::delete('/permission/{id}', [PermissionController::class, 'destroy']);
    //Document
    Route::get('/document', [DocumentController::class, 'index']);
    Route::get('/document/{id}', [DocumentController::class, 'show']);
    Route::post('/document', [DocumentController::class, 'store']);
    Route::put('/document/{id}', [DocumentController::class, 'update']);
    Route::delete('/document/{id}', [DocumentController::class, 'destroy']);
    //Inquery
    Route::delete('/inquiry/{id}', [InquiryController::class, 'destroy']);
    Route::get('/inquiry', [InquiryController::class, 'index']);
    Route::get('/inquiry/{id}', [InquiryController::class, 'show']);
    Route::put('/inquiry/{id}', [InquiryController::class, 'update']);
    //Comment
    Route::get('/comment', [CommentController::class, 'index']);
    Route::get('/comment/{id}', [CommentController::class, 'show']);
    Route::put('/comment/{id}', [CommentController::class, 'update']);
    Route::delete('/comment/{id}', [CommentController::class, 'destroy']);
    //branch
    Route::get('/branch', [BranchController::class, 'index']);
    Route::get('/branch/{id}', [BranchController::class, 'show']);
    Route::post('/branch', [BranchController::class, 'store']);
    Route::put('/branch/{id}', [BranchController::class, 'update']);
    Route::delete('/branch/{id}', [BranchController::class, 'destroy']);
    //page
    Route::get('/page', [PageController::class, 'index']);
    Route::get('/page/{id}', [PageController::class, 'show']);
    Route::post('/page', [PageController::class, 'store']);
    Route::put('/page/{id}', [PageController::class, 'update']);
    Route::delete('/page/{id}', [PageController::class, 'destroy']);
    //banners
    Route::get('/banner', [BannerController::class, 'index']);
    Route::get('/banner/{id}', [BannerController::class, 'show']);
    Route::post('/banner', [BannerController::class, 'store']);
    Route::put('/banner/{id}', [BannerController::class, 'update']);
    Route::delete('/banner/{id}', [BannerController::class, 'destroy']);
    //Region State
    Route::get('/regionstate', [RegionStateController::class, 'index']);
    Route::get('/regionstate/{id}', [RegionStateController::class, 'show']);
    Route::post('/regionstate', [RegionStateController::class, 'store']);
    Route::put('/regionstate/{id}', [RegionStateController::class, 'update']);
    Route::delete('/regionstate/{id}', [RegionStateController::class, 'destroy']);
    //Distinct
    Route::get('/distinct', [DistinctController::class, 'index']);
    Route::get('/distinct/{id}', [DistinctController::class, 'show']);
    Route::post('/distinct', [DistinctController::class, 'store']);
    Route::put('/distinct/{id}', [DistinctController::class, 'update']);
    Route::delete('/distinct/{id}', [DistinctController::class, 'destroy']);
    //Township
    Route::get('/township', [TownshipController::class, 'index']);
    Route::get('/township/{id}', [TownshipController::class, 'show']);
    Route::post('/township', [TownshipController::class, 'store']);
    Route::put('/township/{id}', [TownshipController::class, 'update']);
    Route::delete('/township/{id}', [TownshipController::class, 'destroy']);
    //City
    Route::get('/city', [CityController::class, 'index']);
    Route::get('/city/{id}', [CityController::class, 'show']);
    Route::post('/city', [CityController::class, 'store']);
    Route::put('/city/{id}', [CityController::class, 'update']);
    Route::delete('/city/{id}', [CityController::class, 'destroy']);
    //Role
    Route::post('/role',[RoleController::class,'store']);
    Route::put('/role/{id}',[RoleController::class,'update']);
    Route::delete('role/{id}',[RoleController::class,'destroy']);
    Route::get('/role',[RoleController::class,'index']);
    Route::get('/role/{id}', [RoleController::class,'show']);
    //permission role
    Route::post('/permission-role',[PermissionRoleController::class,'store']);
    Route::put('/permission-role/{id}',[PermissionRoleController::class,'update']);
    Route::delete('permission-role/{id}',[PermissionRoleController::class,'destroy']);
    Route::get('/permission-role',[PermissionRoleController::class,'index']);
    Route::get('/permission-role/{id}', [PermissionRoleController::class,'show']);
    //job career
    Route::get('/jobcareer', [JobCareerController::class, 'index']);
    Route::get('/jobcareer/{id}', [JobCareerController::class, 'show']);
    Route::post('/jobcareer', [JobCareerController::class, 'store']);
    Route::put('/jobcareer/{id}', [JobCareerController::class, 'update']);
    Route::delete('/jobcareer/{id}', [JobCareerController::class, 'destroy']);
    //job applicant
    Route::get('/job-applicant', [JobApplicantController::class, 'index']);
    Route::get('/job-applicant/{id}', [JobApplicantController::class, 'show']);
    Route::put('/job-applicant/{id}', [JobApplicantController::class, 'update']);
    Route::delete('/job-applicant/{id}', [JobApplicantController::class, 'destroy']);
    //file utility remove
    Route::post('/file-utility/remove-by-pk-file-id',[FileUtilityController::class, 'removeByPkFileId']);
    //Form Schema
    Route::get('/formschema', [FormSchemaController::class,'index']);
    Route::get('/formschema/{id}',[FormSchemaController::class,'show']);
    Route::post('/formschema',[FormSchemaController::class,'store']);
    Route::put('/formschema/{id}',[FormSchemaController::class,'update']);
    Route::delete('formschema/{id}',[FormSchemaController::class,'destroy']);
    //FormField
    Route::get('/formfield', [FormFieldController::class,'index']);
    Route::get('/formfield/{id}',[FormFieldController::class,'show']);
    Route::post('/formfield',[FormFieldController::class,'store']);
    Route::put('/formfield/{id}',[FormFieldController::class,'update']);
    Route::delete('formfield/{id}',[FormFieldController::class,'destroy']);
    //formsubmission
    Route::get('/formsubmission', [FormSubmissionController::class,'index']);
    Route::get('/formsubmission/{id}',[FormSubmissionController::class,'show']);
    Route::put('/formsubmission/{id}',[FormSubmissionController::class,'update']);
    Route::delete('formsubmission/{id}',[FormSubmissionController::class,'destroy']);
    //FormSubmissionAttachment
    Route::get('/formsubmissionattachment', [FormSubmissionAttachmentController::class,'index']);
    Route::get('/formsubmissionattachment/{id}',[FormSubmissionAttachmentController::class,'show']);
    Route::put('/formsubmissionattachment/{id}',[FormSubmissionAttachmentController::class,'update']);
    Route::delete('formsubmissionattachment/{id}',[FormSubmissionAttachmentController::class,'destroy']);
    //Form Submission Status log
    Route::get('/form-submission-status-log', [FormSubmissionStatusLogController::class,'index']);
    // Menu Role
    Route::get('/menu-role', [MenuRoleController::class,'index']);
    Route::get('/menu-role/{id}',[MenuRoleController::class,'show']);
    Route::post('/menu-role',[MenuRoleController::class,'store']);
    Route::put('/menu-role/{id}',[MenuRoleController::class,'update']);
    Route::delete('menu-role/{id}',[MenuRoleController::class,'destroy']);
    // Benefit
    Route::get('/benefit',[BenefitController::class,'index']);
    Route::get('/benefit/{id}',[BenefitController::class,'show']);
    Route::post('/benefit',[BenefitController::class,'store']);
    Route::put('/benefit/{id}',[BenefitController::class,'update']);
    Route::delete('/benefit/{id}',[BenefitController::class,'destroy']);
    //faq
    Route::get('/faq',[FaqController::class,'index']);
    Route::get('/faq/{id}',[FaqController::class,'show']);
    Route::post('/faq',[FaqController::class,'store']);
    Route::put('/faq/{id}',[FaqController::class,'update']);
    Route::delete('faq/{id}',[FaqController::class,'destroy']);
    // loan calculator rule
    Route::get('/loan-calculator-rule',[LoanCalculatorRuleController::class,'index']);
    Route::get('/loan-calculator-rule/{id}',[LoanCalculatorRuleController::class,'show']);
    Route::post('/loan-calculator-rule',[LoanCalculatorRuleController::class,'store']);
    Route::put('/loan-calculator-rule/{id}',[LoanCalculatorRuleController::class,'update']);
    Route::delete('/loan-calculator-rule/{id}',[LoanCalculatorRuleController::class,'destroy']);
    // Bod 
    Route::get('/bod',[BodController::class,'index']);
    Route::get('/bod/{id}',[BodController::class,'show']);
    Route::post('/bod',[BodController::class,'store']);
    Route::put('/bod/{id}',[BodController::class,'update']);
    Route::delete('/bod/{id}',[BodController::class,'destroy']);
    // LookUp
    Route::get('/lookup/branch-type', [LookUpController::class, 'getBranchModuleType']);
    Route::get('/lookup/job-career-position', [LookUpController::class, 'getJobCareerModulePosition']);
    Route::get('/lookup/comment-status', [LookUpController::class, 'getCommentModuleStatus']);
    Route::get('/lookup/post-status', [LookUpController::class, 'getPostModuleStatus']);
    Route::get('/lookup/inquire-status', [LookUpController::class, 'getInquireModuleStatus']);
    Route::get('/lookup/job-career-status', [LookUpController::class, 'getJobCareerModuleStatus']);
    Route::get('/lookup/job-applicant-status', [LookUpController::class, 'getJobApplicantStatus']);
    Route::get('/lookup/menu-status', [LookUpController::class, 'getmenuModuleStatus']);
    Route::get('/lookup/menu-item-status', [LookUpController::class, 'getmenuitemModuleStatus']);
    Route::get('/lookup/branch-status', [LookUpController::class, 'getbranchModuleStatus']);
    Route::get('/lookup/page-status', [LookUpController::class, 'getPageModuleStatus']);
    Route::get('/lookup/document-status', [LookUpController::class, 'getDocumentModuleStatus']);
    Route::get('/lookup/banner-status', [LookUpController::class, 'getBannerModuleStatus']);
    Route::get('/lookup/form-field-type', [LookUpController::class, 'getFormFieldModuleFieldType']);
    Route::get('/lookup/form-submission-status', [LookUpController::class, 'getFormSubmissionModuleStatus']);
    Route::get('/lookup/menu-route', [LookUpController::class, 'getMenuModuleMenuRoute']);
    Route::get('/lookup/loan-calculator-rule-type', [LookUpController::class, 'getLoanCalculateRuleType']);
    Route::get('/lookup/templateno', [LookUpController::class, 'getTemplateNo']);
    Route::get('/lookup/job-career-job-type', [LookUpController::class, 'getJobCareerModuleJobType']);
});

// ---- Authentication -------
Route::post('login', [AuthController::class, 'login']);
Route::post('logout', [AuthController::class, 'logout'])->middleware('auth:sanctum');
Route::post('resendotp', [AuthController::class, 'resendOTP']);

// --------- Public View Support Routes -------------
// Menu 
Route::get('/v1/menu', [MenuController::class, 'getMenuByLng']);
Route::get('/v1/menu/parent_child', [MenuController::class, 'getAllMenuChildMenuItemByLng']);
Route::get('/v1/menu/parent_child_footer', [MenuController::class, 'getAllMenuChildMenuItemFooterByLng']);
// Menu Item
Route::get('/v1/menu-item', [MenuItemController::class, 'getMenuItemByLng']);
//Category
Route::get('/v1/category', [CategoryController::class, 'getCategoryByLng']);
Route::get('/v1/category/parent_child', [CategoryController::class, 'getParentChildByLng']);
//Post
Route::get('/v1/post', [PostController::class, 'getPostByLng']);
Route::get('/v1/post/{id}', [PostController::class, 'showDetailById']);
//Tag
Route::get('/v1/tag/search', [TagController::class, 'search']);
// Global search
Route::get('/v1/search', [GlobalSearchController::class, 'search']);
//Comments
Route::post('/v1/comment', [CommentController::class, 'store']);
//Inquery
Route::post('/v1/inquiry', [InquiryController::class, 'store']);
//Document
Route::get('/v1/document', [DocumentController::class, 'getDocumentByLng']);
//Branch
Route::get('/v1/branch', [BranchController::class, 'getBranchByLng']);
Route::get('/v1/branch/head-office', [BranchController::class, 'getHeadOfficeLng']);
//Department
Route::get('/v1/department', [DepartmentController::class, 'getDepartmentByLng']);
//Page
Route::get('/v1/page', [PageController::class, 'getPageByLng']);
Route::get('/v1/page/template_no/{templateNo}', [PageController::class, 'getByTemplateNoLng']);
Route::get('/v1/page/menu_item_id/{menuItemId?}', [PageController::class, 'getPageByMenuItemIdLng']);
Route::get('/v1/page/menu_item_id/{menuItemId?}/published_preview', [PageController::class, 'getPageByMenuItemIdAndPublicPreviewLng']);
Route::get('/v1/page/menu_item_id/{menuItemId?}/category_id/{categoryId}',[PageController::class, 'getPageByMenuItemAndCategoryLng']);
//Banner
Route::get('/v1/banner', [BannerController::class, 'getBannerByLng']);
Route::get('/v1/banner/page_id/{pageId}', [BannerController::class, 'getBannersByPageIdLng']);
//jobcareer
Route::get('/v1/jobcareer', [JobCareerController::class, 'getJobCareerByLng']);
Route::get('/v1/jobcareer/{id}', [JobCareerController::class, 'show']);
//job applicant
Route::post('/v1/job-applicant', [JobApplicantController::class, 'store']);
// Benefit
Route::get('/v1/benefit',[BenefitController::class,'getBenefitByLng']);
//faq
Route::get('/v1/faq',[FaqController::class,'getFaqByLng']);
// Loan Calculate Rule
Route::get('/v1/loan-calculator-rule',[LoanCalculatorRuleController::class,'getLoanCalculatorRuleByLng']);
//Bod
Route::get('/v1/bod',[BodController::class,'getBodByLng']);
//formschema
Route::get('/v1/formschema', [FormSchemaController::class,'getFormSchemaByLng']);
//formfield
Route::get('/v1/formfield', [FormFieldController::class,'getFormFieldByLng']);
Route::get('/v1/formfield/form_schema_id/{formfield}', [FormFieldController::class, 'getFormFieldByFormSchemaIdLng']);
//formsubmission
Route::post('/v1/formsubmission',[FormSubmissionController::class,'store']);
//formsubmissionattachment
Route::post('/v1/formsubmissionattachment',[FormSubmissionAttachmentController::class,'store']);
//Cities
Route::get('/v1/city', [CityController::class, 'getCityByLng']);