<?php

namespace App\Http\Controllers;
use App\Http\Requests\BranchCreateRequest;
use App\Http\Requests\BranchUpdateRequest;
use App\Http\Resources\BranchResource;
use App\Interfaces\IBranchRepository;
use App\Repositories\BranchRepository;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;
use Illuminate\Http\Request;

class BranchController extends RBACController
{
    protected BranchRepository $branchRepository;

    public function __construct(IBranchRepository $branchRepository)
    {
        $this->branchRepository = $branchRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/branch?lng=en 
    public function getBranchByLng()
    {
        try {
            $lng = request()->query('lng');
            $branches = $this->branchRepository->getBranchByLng($lng);
            return ApiResponse::sendResponse(BranchResource::collection($branches), 'Branches (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Branches');
        }
    }

    public function index(Request $request)
    {
        try {
            $allBranches =request()->query('q');
            $branchType =request()->query('t');
            $q=$request->input('search');
            if ($allBranches) {
                $branches = $this->branchRepository->dropdownBranch();
                return ApiResponse::sendResponse($branches, 'Branches retrieved successfully');
            }
            if ($branchType) {
                $branches = $this->branchRepository->onlyBranchType();
                return ApiResponse::sendResponse($branches, 'Only Branches Type retrieved successfully');
            }
            if($q) {
                $branchandATM = $this->branchRepository->seachBranch($q);
                return ApiResponse::sendResponse(BranchResource::collection($branchandATM), 'Branches retrieved successfully');
            }
            $departmentId = request()->query('department_id');
            $cityId = request()->query('city_id');
            $townshipId = request()->query('township_id');
            $regionStateId = request()->query('region_state_id');
            $distinctId = request()->query('distinct_id');
            $branches = $this->branchRepository->getAll($departmentId, $cityId, $townshipId, $regionStateId,$distinctId);
            return ApiResponse::sendResponse(BranchResource::collection($branches), 'Branches retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve branches');
        }
    }

    public function show($id)
    {
        try {
            $branch = $this->branchRepository->getById($id);
            if (!$branch) {
                return ApiResponse::sendResponseFailed([], 'Branch not found', 404);
            }
            return ApiResponse::sendResponse(new BranchResource($branch), 'Branch retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve branch');
        }
    }

    public function store(BranchCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $data = $request->validated();
            $branch = $this->branchRepository->createBranch($data);
            return ApiResponse::sendResponse(new BranchResource($branch), 'Branch created successfully');
        } catch (\Exception $e) {
           
            return ApiResponse::sendResponseFailed([], 'Failed to create branch');
        }
    }

    public function update(BranchUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $data = $request->validated();
            $branch = $this->branchRepository->getById($id);
            if (!$branch) {
                return ApiResponse::sendResponseFailed([], 'Branch not found', 404);
            }
            $branch = $this->branchRepository->updateBranch($id, $data);
            return ApiResponse::sendResponse(new BranchResource($branch), 'Branch updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update branch');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $result = $this->branchRepository->deleteBranch($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Branch not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete branch');
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/branch/head-office?lng=en 
    public function getHeadOfficeLng()
    {
        try {
            $branches = $this->branchRepository->getHeadOffice();
            return ApiResponse::sendResponse(BranchResource::collection($branches), 'Head Office branches retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve head office branches');
        }
    }

}