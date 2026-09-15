<?php

namespace App\Http\Controllers;

use App\Interfaces\ILookUpRepository;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Log;

class LookUpController extends RBACController
{
    protected ILookUpRepository $lookupRepo;

    public function __construct(ILookUpRepository $lookupRepo)
    {
        $this->lookupRepo = $lookupRepo;
    }

    public function getBranchModuleType()
    {
        try{
            $branchtype = $this->lookupRepo->getBranchModuleType();

            if (is_string($branchtype)) {
                $branchtype = json_decode($branchtype, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $branchtype,
                'message' => 'Branch Type retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve branch type');
        }

    }

    public function getJobCareerModulePosition()
    {
        try{
            $jobpositions = $this->lookupRepo->getJobCareerModulePosition();
            if (is_string($jobpositions)) {
                $jobpositions = json_decode($jobpositions, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $jobpositions,
                'message' => 'Job Career Position retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Job Career Position');
        }

    }

    public function getCommentModuleStatus()
    {
        try{
            $commentstatus = $this->lookupRepo->getCommentModuleStatus();
            if (is_string($commentstatus)) {
                $commentstatu = json_decode($commentstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $commentstatu,
                'message' => 'Comment Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Comment Status');
        }

    }

    public function getPostModuleStatus()
    {
        try{
            $poststatus = $this->lookupRepo->getPostModuleStatus();
            if (is_string($poststatus)) {
                $poststatuss = json_decode($poststatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $poststatuss,
                'message' => 'Post Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Post Status');
        }
    }

    public function getInquireModuleStatus()
    {
        try{
            $inquirestatus = $this->lookupRepo->getInquireModuleStatus();
            if (is_string($inquirestatus)) {
                $inquirestatus = json_decode($inquirestatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $inquirestatus,
                'message' => 'Inquire Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Inquire Status');
        }
    }

    public function getJobCareerModuleStatus()
    {
        try{
            $jobcareerstatus = $this->lookupRepo->getJobCareerModuleStatus();
            if (is_string($jobcareerstatus)) {
                $jobcareerstatus = json_decode($jobcareerstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $jobcareerstatus,
                'message' => 'Job Career Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Job Career Status');
        }
    }

    public function getJobApplicantStatus()
    {
        try{
            $jobapplicantstatus = $this->lookupRepo->getJobApplicantModuleStatus();
            if (is_string($jobapplicantstatus)) {
                $jobapplicantstatus = json_decode($jobapplicantstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $jobapplicantstatus,
                'message' => 'Job Applicant Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Job Applicant Status');
        }
    }

    public function getmenuModuleStatus()
    {
        try{
            $menustatus = $this->lookupRepo->getmenuModuleStatus();
            if (is_string($menustatus)) {
                $menustatus = json_decode($menustatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $menustatus,
                'message' => 'Menus Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Menus Status');
        }
    }

    public function getmenuitemModuleStatus()
    {
        try{
            $menuitemstatus = $this->lookupRepo->getmenuitemModuleStatus();
            if (is_string($menuitemstatus)) {
                $menuitemstatus = json_decode($menuitemstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $menuitemstatus,
                'message' => 'Menus Item Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Menus Item Status');
        }
    }

    public function getbranchModuleStatus()
    {
        try{
            $branchstatus = $this->lookupRepo->getbranchModuleStatus();
            if (is_string($branchstatus)) {
                $branchstatus = json_decode($branchstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $branchstatus,
                'message' => 'Branch Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Branch Status');
        }
    }

    public function getPageModuleStatus()
    {
        try{
            $pagestatus = $this->lookupRepo->getPageModuleStatus();
            if (is_string($pagestatus)) {
                $pagestatus = json_decode($pagestatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $pagestatus,
                'message' => 'Page Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Page Status');
        }
    }

    public function getDocumentModuleStatus()
    {
        try{
            $documentstatus = $this->lookupRepo->getDocumentModuleStatus();
            if (is_string($documentstatus)) {
                $documentstatus = json_decode($documentstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $documentstatus,
                'message' => 'Document Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Document Status');
        }
    }

    public function getBannerModuleStatus()
    {
        try{
            $bannerStatus = $this->lookupRepo->getBannerModuleStatus();
            if (is_string($bannerStatus)) {
                $bannerStatus = json_decode($bannerStatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $bannerStatus,
                'message' => 'Banner Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Banner Status');
        }
    }

    public function getFormFieldModuleFieldType()
    {
        try{
            $fieldtype = $this->lookupRepo->getFormFieldModuleFieldType();
            if (is_string($fieldtype)) {
                $fieldtype = json_decode($fieldtype, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $fieldtype,
                'message' => 'Field Type retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Field Type');
        }
    }

    public function getFormSubmissionModuleStatus()
    {
        try{
            $formsubmissionstatus = $this->lookupRepo->getFormSubmissionModuleStatus();
            if (is_string($formsubmissionstatus)) {
                $formsubmissionstatus = json_decode($formsubmissionstatus, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $formsubmissionstatus,
                'message' => 'Form Submission Status retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Form Submission Status');
        }
    }

    public function getMenuModuleMenuRoute()
    {
        try{
            $menuroute = $this->lookupRepo->getMenuModuleMenuRoute();
            if (is_string($menuroute)) {
                $menuroute = json_decode($menuroute, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $menuroute,
                'message' => 'Menu Route retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Menu Route');
        }
    }

    public function getLoanCalculateRuleType()
    {
        try{
            $ruletype = $this->lookupRepo->getLoanCalculateRuleType();
            if (is_string($ruletype)) {
                $ruletype = json_decode($ruletype, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $ruletype,
                'message' => 'Rule Type retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Rule Type');
        }
    }

    public function getTemplateNo()
    {
        try{
            $templateNo = $this->lookupRepo->getTemplateNo();
            if (is_string($templateNo)) {
                $templateNo = json_decode($templateNo, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $templateNo,
                'message' => 'Template No retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Template No');
        }
    }

    public function getJobCareerModuleJobType()
    {
        try{
            $jobType = $this->lookupRepo->getJobCareerModuleJobType();
            if (is_string($jobType)) {
                $jobType = json_decode($jobType, true);
            }
            return response()->json([
                'success' => true,
                'data'    => $jobType,
                'message' => 'Job Type retrieved successfully.'
            ], 200);
        }catch (\Exception $e){
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Job Type');
        }
    }
}