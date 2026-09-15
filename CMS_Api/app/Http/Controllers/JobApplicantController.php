<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Http\Requests\JobApplicantCreateRequest;
use App\Http\Requests\JobApplicantUpdateRequest;
use App\Http\Resources\JobApplicantResource;
use App\Interfaces\IJobApplicantRepository;
use Illuminate\Support\Facades\Cache;

class JobApplicantController extends RBACController
{
    protected IJobApplicantRepository $jobApplicantRepository;

    public function __construct(IJobApplicantRepository $jobApplicantRepository)
    {
        $this->jobApplicantRepository = $jobApplicantRepository;
    }

    public function index()
    {
        try {
            $jobApplicants = $this->jobApplicantRepository->getAllJobApplicants();
            return ApiResponse::sendResponse(JobApplicantResource::collection($jobApplicants)->resolve(), 'Job applicants retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve job applicants');
        }
    }

    public function show($id)
    {
        try {
            $jobApplicant = $this->jobApplicantRepository->getJobApplicantById($id);
            if (!$jobApplicant) {
                return ApiResponse::sendResponseFailed([], 'Job applicant not found', 404);
            }
            return ApiResponse::sendResponse(new JobApplicantResource($jobApplicant), 'Job applicant retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve job applicant');
        }
    }

    public function store(JobApplicantCreateRequest $request)
    {
        try {
            $data = $request->validated();
            if($request->hasFile('attached_file_cv_url')) {
                $file = $request->file('attached_file_cv_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_cv_url'] = $path;
            }
            if($request->hasFile('attached_file_project_url')) {
                $file = $request->file('attached_file_project_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_project_url'] = $path;
            }
            if($request->hasFile('attached_file_other_url')) {
                $file = $request->file('attached_file_other_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_other_url'] = $path;
            }
            $jobApplicant = $this->jobApplicantRepository->createJobApplicant($data);
            return ApiResponse::sendResponse(new JobApplicantResource($jobApplicant), 'Job applicant created successfully'); 
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed(['error' => $e->getMessage()],'Failed to create job applicant');
        }
    }

    public function update(JobApplicantUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $data = $request->validated();
            if($request->hasFile('attached_file_cv_url')) {
                $file = $request->file('attached_file_cv_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_cv_url'] = $path;
            }
            if($request->hasFile('attached_file_project_url')) {
                $file = $request->file('attached_file_project_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_project_url'] = $path;
            }
            if($request->hasFile('attached_file_other_url')) {
                $file = $request->file('attached_file_other_url');
                $path = $file->store('job_applicants', 'public');
                $data['attached_file_other_url'] = $path;
            }
            $updated = $this->jobApplicantRepository->updateJobApplicant($id, $data);
            if (!$updated) {
                return ApiResponse::sendResponseFailed([], 'Job applicant not found', 404);
            }
            return ApiResponse::sendResponse([], 'Job applicant updated successfully'); 
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed(['error' => $e->getMessage()],'Failed to update job applicant');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->jobApplicantRepository->deleteJobApplicant($id);
            if (!$deleted) {
                return ApiResponse::sendResponseFailed([], 'Job applicant not found', 404);
            }
            return ApiResponse::sendResponse([], 'Job applicant deleted successfully'); 
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed(['error' => $e->getMessage()],'Failed to delete job applicant');
        }
    }
}