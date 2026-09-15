<?php

namespace App\Http\Controllers;

use App\Interfaces\IFormSubmissionRepository;
use App\Http\Requests\FormSubmissionCreateRequest;
use App\Http\Requests\FormSubmissionUpdateRequest;
use App\Http\Resources\FormSubmissionResource;
use App\Responses\ApiResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class FormSubmissionController extends RBACController
{
    protected IFormSubmissionRepository $repo;

    public function __construct(IFormSubmissionRepository $repo)
    {
        $this->repo = $repo;
    }

    public function index(Request $request)
    {
        try {
            $formSchemaId = $request->query('form_schema_id');

            $data = $this->repo->getAll($formSchemaId);

            return ApiResponse::sendResponse(FormSubmissionResource::collection($data)->resolve(),'Form submissions retrieved successfully.');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve submissions.');
        }
    }

    public function show($id)
    {
        try {
            $data = $this->repo->getById($id);

            if (!$data) {
                return ApiResponse::sendResponseFailed([], 'Submission not found.' , 404);
            }

            return ApiResponse::sendResponse(new FormSubmissionResource($data),'Submission retrieved successfully.');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve submission.');
        }
    }

    public function store(FormSubmissionCreateRequest $request)
    {
        try {
            $data = $this->repo->create($request->validated());

            return ApiResponse::sendResponse(
                new FormSubmissionResource($data),
                'Form submitted successfully.'
            );

        } catch (\Exception $e) {
            
            return ApiResponse::sendResponseFailed([], 'Failed to submit form.');
        }
    }

    public function update(FormSubmissionUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $data = $this->repo->update($id, $request->validated());

            if (!$data) {
                return ApiResponse::sendResponseFailed([], 'Submission not found.' ,404);
            }

            return ApiResponse::sendResponse(new FormSubmissionResource($data),'Submission updated successfully.');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update submission.');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $result = $this->repo->delete($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Form Submission not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete submission.');
        }
    }
}