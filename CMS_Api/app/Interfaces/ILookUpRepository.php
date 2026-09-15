<?php

namespace App\Interfaces;

interface ILookUpRepository{
    public function getBranchModuleType();
    public function getJobCareerModulePosition();
    public function getCommentModuleStatus();
    public function getPostModuleStatus();
    public function getInquireModuleStatus();
    public function getJobCareerModuleStatus();
    public function getJobApplicantModuleStatus();
    public function getmenuModuleStatus();
    public function getmenuitemModuleStatus();
    public function getbranchModuleStatus();
    public function getPageModuleStatus();
    public function getDocumentModuleStatus();
    public function getBannerModuleStatus();
    public function getFormFieldModuleFieldType();
    public function getFormSubmissionModuleStatus();
    public function getMenuModuleMenuRoute();
    public function getLoanCalculateRuleType();
    public function getTemplateNo();
    public function getJobCareerModuleJobType();
}