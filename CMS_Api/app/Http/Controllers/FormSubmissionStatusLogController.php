<?php

namespace App\Http\Controllers;

use App\Interfaces\IFormSubmissionStatusLogRepository;
use App\Responses\ApiResponse;
use App\Http\Resources\FormSubmissionStatusLogResource;

class FormSubmissionStatusLogController extends RBACController
{
    protected IFormSubmissionStatusLogRepository $repo;

    public function __construct(IFormSubmissionStatusLogRepository $repo)
    {
        $this->repo = $repo;
    }

    public function index()
    {
        try{
            $submissionLog = $this->repo->index();
             return ApiResponse::sendResponse(FormSubmissionStatusLogResource::collection($submissionLog)->resolve(),'Form submissions retrieved successfully.');
        }catch (\Exception $e){
           return ApiResponse::sendResponseFailed([], 'Failed to retrieve Form Submission Status log.');
        }
    }
}