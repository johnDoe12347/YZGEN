<?php

namespace App\Repositories;
use App\Interfaces\ILookUpRepository;

class LookUpRepository implements ILookUpRepository 
{
        public function getBranchModuleType()
        {
            return env('BRANCH_MODULE_TYPE');
        }

        public function getCommentModuleStatus()
        {
            return env('COMMENT_MODULE_STATUS');
        }

        public function getJobCareerModulePosition()
        {
            return env('JOBCAREER_MODULE_POSITION');
        }
        
        public function getPostModuleStatus()
        {
            return env('POST_MODULE_STATUS');
        }

        public function getInquireModuleStatus()
        {
            return env('INQUIRE_MODULE_STATUS');
        }

        public function getJobCareerModuleStatus()
        {
            return env('JOBCAREER_MODULE_STATUS');
        }

        public function getJobApplicantModuleStatus()
        {
            return env('JOBAPPLICANT_MODULE_STATUS');
        }

        public function getmenuModuleStatus()
        {
            return env('MENU_MODULE_STATUS');
        }

        public function getmenuitemModuleStatus()
        {
            return env('MENUITEM_MODULE_STATUS');
        }

        public function getbranchModuleStatus()
        {
            return env('BRANCH_MODULE_STATUS');
        }

        public function getPageModuleStatus()
        {
            return env('PAGE_MODULE_STATUS');
        }

        public function getDocumentModuleStatus()
        {
            return env('DOCUMENT_MODULE_STATUS');
        }

        public function getBannerModuleStatus()
        {
            return env('BANNER_MODULE_STATUS');
        }

        public function getFormFieldModuleFieldType()
        {
            return env('FORMFIELD_MODULE_FIELDTYPE');
        }

        public function getFormSubmissionModuleStatus()
        {
            return env('FORMSUBMISSIONS_MODULE_STATUS');
        }

        public function getMenuModuleMenuRoute()
        {
            return env('MENU_MODULE_ROUTE');
        }

        public function getLoanCalculateRuleType()
        {
            return env('LOAN_CALCULATE_RULE_MODULE_RULE_TYPE');
        }

        public function getTemplateNo()
        {
            return env('TEMPLATE_NO');
        }

        public function getJobCareerModuleJobType()
        {
            return env('JOBCAREER_MODULE_JOBTYPE');
        }
}