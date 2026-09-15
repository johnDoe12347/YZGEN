<?php

namespace App\Http\Controllers;

use App\Interfaces\IFormFieldRepository;
use App\Http\Requests\FormFieldCreateRequest;
use App\Http\Requests\FormFieldUpdateRequest;
use App\Http\Resources\FormFieldResource;
use App\Responses\ApiResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class FormFieldController extends RBACController
{
    protected IFormFieldRepository $repo;
    public function __construct(IFormFieldRepository $repo)
    {
        $this->repo = $repo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/formfield?lng=en 
    public function getFormFieldByLng()
    {
        try {
            $lng = request()->query('lng');
            $formfields = $this->repo->getByLng($lng);
            return ApiResponse::sendResponse(FormFieldResource::collection($formfields), 'Form fields (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Form fields');
        }
    }

    public function index(Request $request)
    {
        try {
            $pageId = $request->query('page_id');
            $data = $this->repo->getAll($pageId);

            return ApiResponse::sendResponse(FormFieldResource::collection($data)->resolve(),'Form fields retrieved successfully.');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve form fields.');
        }
    }

    public function show($id)
    {
        try {
            $field = $this->repo->getById($id);

            if (!$field) {
                return ApiResponse::sendResponseFailed([], 'Form field not found.' , 404);
            }

            return ApiResponse::sendResponse(new FormFieldResource($field),'Form field retrieved successfully.'
            );
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve form field.');
        }
    }

    public function store(FormFieldCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $field = $this->repo->create($request->validated());

            if (!$field) {
                return ApiResponse::sendResponseFailed([], 'Creation failed');
            }

            return ApiResponse::sendResponse(new FormFieldResource($field),'Form field created successfully.'
            );
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create form field.');
        }
    }

    public function update(FormFieldUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $field = $this->repo->update($id, $request->validated());

            if (!$field) {
                return ApiResponse::sendResponseFailed([], 'Form field not found.',404);
            }

            return ApiResponse::sendResponse(
                new FormFieldResource($field),
                'Form field updated successfully.'
            );
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update form field.');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->repo->delete($id);

            if (!$deleted) {
                return ApiResponse::sendResponseFailed([], 'Form field not found' ,404);
            }

            return ApiResponse::sendResponse([], 'Form field deleted successfully.');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete form field.');
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/formfield/form_schema_id/1?lng=en 
    public function getFormFieldByFormSchemaIdLng($formSchemaId)
    {
        try {
            $lng = request()->query('lng');
            $pages = $this->repo->getFormFieldByFormSchemaId($formSchemaId, $lng);
            if ($pages->isEmpty()) {
                return ApiResponse::sendResponseFailed([], 'Form Fields not found', 404);
            }
            return ApiResponse::sendResponse( FormFieldResource::collection($pages), 'Form Fields retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], $e->getMessage(), 500);
        }
    }
}