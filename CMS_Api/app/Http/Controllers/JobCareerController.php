<?php

namespace App\Http\Controllers;
use App\Responses\ApiResponse;
use App\Interfaces\IJobCareerRepository;
use App\Http\Requests\JobCareerCreateRequest;
use App\Http\Requests\JobCareerUpdateRequest;
use App\Http\Resources\JobCareerResource;
use Illuminate\Support\Facades\Log;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Cache;

class JobCareerController extends RBACController
{
    protected IJobCareerRepository $jobCareerRepository;

    public function __construct(IJobCareerRepository $jobCareerRepository)
    {
        $this->jobCareerRepository = $jobCareerRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/jobcareer?lng=en 
    public function getJobCareerByLng()
    {
        try {
            $lng = request()->query('lng');
            $jobCareers = $this->jobCareerRepository->getByLng($lng);
            return ApiResponse::sendResponse(JobCareerResource::collection($jobCareers), 'Job careers (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Job careers');
        }
    }

    public function index(Request $request)
    {
        try {
            $allCareer = request()->query('q');
            $keyword = $request->input('search');
            if($allCareer) {
                $jobCareers = $this->jobCareerRepository->dropdownCareer();
                return ApiResponse::sendResponse($jobCareers, 'Job careers retrieved successfully');
            }
            if($keyword) {
                $jobCareers = $this->jobCareerRepository->searchByKeyword($keyword);
                return ApiResponse::sendResponse(JobCareerResource::collection($jobCareers), 'Job careers retrieved successfully');
            }
            $categoryId = request()->query('category_id');
            $menuId = request()->query('menu_id');
            $menuItemId = request()->query('menu_item_id');
            $jobCareers = $this->jobCareerRepository->getAllJobCareers($categoryId, $menuId, $menuItemId);
            return ApiResponse::sendResponse(JobCareerResource::collection($jobCareers)->resolve(), 'Job careers retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve job careers');
        }
    }

    public function show($id)
    {
        try {
            $jobCareer = $this->jobCareerRepository->getJobCareerById($id);
            if (!$jobCareer) {
                return ApiResponse::sendResponseFailed([], 'Job career not found', 404);
            }
            return ApiResponse::sendResponse(new JobCareerResource($jobCareer), 'Job career retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve job career');
        }
    }

    public function store(JobCareerCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $data = $request->validated();
            $jobCareer = $this->jobCareerRepository->createJobCareer($data);
            return ApiResponse::sendResponse(new JobCareerResource($jobCareer), 'Job career created successfully'); 
            } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed(['error' => $e->getMessage()],'Failed to create job career');
        }catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create job career');
        }
    }

    public function update(JobCareerUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $data = $request->validated();
            $jobCareer = $this->jobCareerRepository->updateJobCareer($id, $data);
            if (!$jobCareer) {
                return ApiResponse::sendResponseFailed([], 'Job career not found', 404);
            }
            return ApiResponse::sendResponse(new JobCareerResource($jobCareer), 'Job career updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update job career');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->jobCareerRepository->deleteJobCareer($id);

            if (!$deleted['success']) {
                $status = $deleted['message'] === 'Job Career not found' ? 404 : 400;
                return response()->json(['success' => false,'message' => $deleted['message']], $status);
            }
            return response()->json(['success' => true, 'message' => $deleted['message'] ], 200);

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete job career');
        }
    }
}