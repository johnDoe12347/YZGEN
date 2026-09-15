<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IDepartmentRepository;
use App\Http\Requests\DepartmentCreateRequest;
use App\Http\Requests\DepartmentUpdateRequest;
use App\Http\Resources\DepartmentResource;
use Illuminate\Support\Facades\Cache;

class DepartmentController extends RBACController
{
    protected IDepartmentRepository $departmentRepository;

    public function __construct(IDepartmentRepository $departmentRepository)
    {
        $this->departmentRepository = $departmentRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/department?lng=en 
    public function getDepartmentByLng()
    {
        try {
            $lng = request()->query('lng');
            $departments = $this->departmentRepository->getDepartmentByLng($lng);
            return ApiResponse::sendResponse($departments, 'Departments for Service/HelpDesk (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve departments');
        }
    }
    public function index()
    {
        try {
            $allDepartments = request()->query('q');
            if($allDepartments) {
                $departments = $this->departmentRepository->dropdownDepartment();
                return ApiResponse::sendResponse($departments, 'Departments for all dropdown bind process (backOffice) retrieved successfully');
            }
            $departments = $this->departmentRepository->getAll();
            return ApiResponse::sendResponse(DepartmentResource::collection($departments)->resolve(),'Departments retrieved successfully'
            );
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve departments');
        }
    }

    public function show($id)
    {
        try {
            $department = $this->departmentRepository->getById($id);
            if (!$department) {
                return ApiResponse::sendResponseFailed([], 'Department not found', 404);
            }
            return ApiResponse::sendResponse(new DepartmentResource($department), 'Department retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve department');
        }
    }

    public function store(DepartmentCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $data = $request->validated();
            $department = $this->departmentRepository->create($data);
            return ApiResponse::sendResponse(new DepartmentResource($department), 'Department created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create department');
        }
    }

    public function update(DepartmentUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $data = $request->validated();
            $updated = $this->departmentRepository->update($id, $data);
            if (!$updated) {
                return ApiResponse::sendResponseFailed([], 'Department not found', 404);
            }
            return ApiResponse::sendResponse(new DepartmentResource($updated), 'Department updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update department');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->departmentRepository->delete($id);
            if (!$deleted['success']) {

                $status = $deleted['message'] === 'Department not found' ? 404 : 400;

                return response()->json(['success' => false,'message' => $deleted['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $deleted['message'] ], 200);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete department');
        }
    }
}