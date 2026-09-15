<?php

namespace App\Http\Controllers;

use App\Http\Requests\BodCreateRequest;
use App\Http\Requests\BodUpdateRequest;
use App\Http\Resources\BodResource;
use App\Interfaces\IBodRepository;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class BodController extends RBACController
{
    protected IBodRepository $repo;
    protected string $menuKey = 'Board Of Directors';

    public function __construct(IBodRepository $repo)
    {
        $this->repo = $repo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/bod?lng=en 
    public function getBodByLng()
    {
        try {
            $lng = request()->query('lng');
            $bods = $this->repo->getByLng($lng);
            return ApiResponse::sendResponse(BodResource::collection($bods), 'Bod (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Bod');
        }
    }

    public function index()
    {
        try {
            $Bods = request()->query('q');
            $Bods = $this->repo->getAll();
            return ApiResponse::sendResponse(BodResource::collection($Bods), 'Bods retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Bods');
        }
    }

    public function store(BodCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();
            if($request->hasFile('profile_url')){
                $iconfile = $request->file('profile_url');
                $path = $iconfile->store('bod_profile_img','public');
                $data['profile_url'] = $path;
            }
            $Bod = $this->repo->create($data);

            return ApiResponse::sendResponse(new BodResource($Bod), 'Bod created successfully', 201);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create Bod');
        }
    }

    public function show($id)
    {
        try {
            $Bod = $this->repo->getById($id);

            if (!$Bod) {
                return ApiResponse::sendResponseFailed([], 'Bod not found', 404);
            }

            return ApiResponse::sendResponse(new BodResource($Bod), 'Bod retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Bod');
        }
    }

    public function update(BodUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $Bod = $this->repo->getById($id);
            if (!$Bod) {
                return ApiResponse::sendResponseFailed([], 'Bod not found', 404);
            }
            $data = $request->validated();
            if($request->hasFile('profile_url')){
                $iconfile = $request->file('profile_url');
                $path = $iconfile->store('bod_profile_img','public');
                $data['profile_url'] = $path;
            }
            $updatedBod = $this->repo->update($id, $data);

            return ApiResponse::sendResponse(new BodResource($updatedBod), 'Bod updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update Bod');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $Bod = $this->repo->getById($id);

            if (!$Bod) {
                return ApiResponse::sendResponseFailed([], 'Bod not found', 404);
            }
            $this->repo->delete($id);
            return ApiResponse::sendResponse([], 'Bod deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete Bod');
        }
    }
}