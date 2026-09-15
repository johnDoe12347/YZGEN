<?php

namespace App\Http\Controllers;

use App\Http\Requests\BenefitCreateRequest;
use App\Http\Requests\BenefitUpdateRequest;
use App\Http\Resources\BenefitResource;
use App\Interfaces\IBenefitRepository;
use App\Responses\ApiResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class BenefitController extends RBACController
{
    protected IBenefitRepository $repo;

    public function __construct(IBenefitRepository $repo)
    {
        $this->repo = $repo;
    }
    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/benefit?lng=en 
    public function getBenefitByLng()
    {
        try {
            $lng = request()->query('lng');
            $benefits = $this->repo->getByLng($lng);
            return ApiResponse::sendResponse(BenefitResource::collection($benefits), 'Benefits (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Benefits');
        }
    }

    public function index()
    {
        try {
            $allBenefits = request()->query('q');

            if($allBenefits) {
                $benefits = $this->repo->dropdownBenefit();
                return ApiResponse::sendResponse($benefits, 'Benefits retrieved successfully');
            }
            
            $benefits = $this->repo->getAllBenefit();
            return ApiResponse::sendResponse( BenefitResource::collection($benefits), 'Benefits retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Benefits');
        }
    }

    public function store(BenefitCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();

            if ($request->hasFile('icon_path_url')) {
                $path = $request->file('icon_path_url')->store('benefits_icon', 'public');
                $data['icon_path_url'] = $path;
            }

            $benefit = $this->repo->createBenefit($data);

            return ApiResponse::sendResponse(new BenefitResource($benefit), 'Benefit created successfully', 201);
        } catch (\Exception $e) {
            
            return ApiResponse::sendResponseFailed([], 'Failed to create Benefit');
        }
    }

    public function show($id)
    {
        try {
            $benefit = $this->repo->getBenefitById($id);

            if (!$benefit) {
                return ApiResponse::sendResponseFailed([], 'Benefit not found', 404);
            }

            return ApiResponse::sendResponse(new BenefitResource($benefit), 'Benefit retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Benefit');
        }
    }

    public function update(BenefitUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $benefit = $this->repo->getBenefitById($id);

            if (!$benefit) {
                return ApiResponse::sendResponseFailed([], 'Benefit not found', 404);
            }

            $data = $request->validated();

            if ($request->hasFile('icon_path_url')) {
                if ($benefit->icon_path_url) {
                    Storage::disk('public')->delete($benefit->icon_path_url);
                }
                
                $path = $request->file('icon_path_url')->store('benefits_icon', 'public');
                $data['icon_path_url'] = $path;
            }

            $updatedBenefit = $this->repo->updateBenefit($id, $data);

            return ApiResponse::sendResponse(new BenefitResource($updatedBenefit), 'Benefit updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update Benefit');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $benefit = $this->repo->getBenefitById($id);

            if (!$benefit) {
                return ApiResponse::sendResponseFailed([], 'Benefit not found', 404);
            }

            $this->repo->deleteBenefit($id);

            Storage::disk('public')->delete($benefit->icon_path_url);

            return ApiResponse::sendResponse([], 'Benefit deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete Benefit');
        }
    }
}