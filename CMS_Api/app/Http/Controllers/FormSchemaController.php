<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IFormSchemaRepository;
use App\Http\Requests\FormSchemaCreateRequest;
use App\Http\Requests\FormSchemaUpdateRequest;
use App\Http\Resources\FormSchemaResource;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class FormSchemaController extends RBACController
{
    protected IFormSchemaRepository $formschemRepo;

    public function __construct(IFormSchemaRepository $formschemRepo)
    {
        $this->formschemRepo = $formschemRepo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/formschema?lng=en 
    public function getFormSchemaByLng()
    {
        try {
            $lng = request()->query('lng');
            $formschemas = $this->formschemRepo->getByLng($lng);
            return ApiResponse::sendResponse(FormSchemaResource::collection($formschemas), 'Form Schemas (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Form Schemas');
        }
    }

    public function index(Request $request)
    {
        try {
            $pageId = $request->query('page_id');
            $lng = request()->query('lng');
            $allFormSchemas = $request->query('q');

            if($allFormSchemas)
            {
                $shcemas = $this->formschemRepo->dropdownFormSchema();
                return ApiResponse::sendResponse($shcemas,'Form Schemas retrieved successfully.');
            }

            if($lng) {
                $schemas = $this->formschemRepo->getByLng($lng);
                return ApiResponse::sendResponse(FormSchemaResource::collection($schemas), 'Form schemas retrieved successfully');
            }

            $formSchemas = $this->formschemRepo->getAll($pageId);

            return ApiResponse::sendResponse(FormSchemaResource::collection($formSchemas)->resolve(),'Form schemas retrieved successfully.');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve form schemas.');
        }
    }

    public function show($id)
    {
        try {
            $formSchema = $this->formschemRepo->getById($id);

            if (!$formSchema) {
                return ApiResponse::sendResponseFailed([],'Form schema not found.',404);
            }

            return ApiResponse::sendResponse(new FormSchemaResource($formSchema),'Form schema retrieved successfully.');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve form schema.');
        }
    }

    public function store(FormSchemaCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $formSchema = $this->formschemRepo->create($request->validated());

            if (!$formSchema) {
                return ApiResponse::sendResponseFailed([], 'Creation failed');
            }

            return ApiResponse::sendResponse( new FormSchemaResource($formSchema),'Form schema created successfully.');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to create form schema.');
        }
    }

    public function update(FormSchemaUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $formSchema = $this->formschemRepo->getById($id);

            if (!$formSchema) {
                return ApiResponse::sendResponseFailed([], 'Form schema not found.',404 );
            }

            $updated = $this->formschemRepo->update($id, $request->validated());

            return ApiResponse::sendResponse(new FormSchemaResource($updated),'Form schema updated successfully.');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to update form schema.');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $result = $this->formschemRepo->delete($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Form Schema not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete form schema.');
        }
    }
}