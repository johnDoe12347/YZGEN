<?php

namespace App\Http\Controllers;

use App\Http\Controllers\RBACController;
use App\Http\Requests\FormSubmissionAttchmentCreateRequest;
use App\Http\Requests\FormSubmissionAttchmentUpdateRequest;
use App\Http\Resources\FormSubmissionAttachmentResource;
use App\Interfaces\IFormSubmissionAttachmentRepository;
use App\Responses\ApiResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class FormSubmissionAttachmentController extends RBACController
{
    protected IFormSubmissionAttachmentRepository  $attachmentRepository;

    public function __construct(IFormSubmissionAttachmentRepository $attachmentRepository) 
    {
        $this->attachmentRepository = $attachmentRepository;
    }

    public function index(Request $request)
    {
        try {
            $pageId = $request->query('page_id');
            $attachments = $this->attachmentRepository->getAll($pageId);

            return ApiResponse::sendResponse(FormSubmissionAttachmentResource::collection($attachments)->resolve(),'Attachments retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve attachments');
        }
    }

    public function show($id)
    {
        try {
            $attachment = $this->attachmentRepository->getById($id);

            if (!$attachment) {
                return ApiResponse::sendResponseFailed([],'Attachment not found',404);
            }

            return ApiResponse::sendResponse(new FormSubmissionAttachmentResource($attachment),'Attachment retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve attachment');
        }
    }

    public function store(FormSubmissionAttchmentCreateRequest $request)
    {
        try {
            $data = $request->validated();

            $file = $request->file('file_path');

            $data['file_path'] = $file->store('attachments', 'public');
            $data['original_name'] = $file->getClientOriginalName();
            $data['mime_type'] = $file->getMimeType();
            $data['file_size'] = $file->getSize();

            $attachment = $this->attachmentRepository->create($data);

            return ApiResponse::sendResponse(
                new FormSubmissionAttachmentResource($attachment),
                'Attachment created successfully'
            );

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create attachment');
        }
    }

    public function update(FormSubmissionAttchmentUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {

            $data = $request->validated();
            if ($request->hasFile('file_path')) {
                $file = $request->file('file_path');
                $path = $file->store('attachments', 'public');
                $data['file_path'] = $path;
                $data['original_name'] = $file->getClientOriginalName();
                $data['mime_type'] = $file->getMimeType();
                $data['file_size'] = $file->getSize();
            }
            $attachment = $this->attachmentRepository->update($id, $data);

            if (!$attachment) {
                return ApiResponse::sendResponseFailed([], 'Attachment not found', 404);
            }

            return ApiResponse::sendResponse(
                new FormSubmissionAttachmentResource($attachment),
                'Attachment updated successfully'
            );

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update attachment');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $attachment = $this->attachmentRepository->getById($id);

            if (!$attachment) {
                return ApiResponse::sendResponseFailed([],'Attachment not found',404);
            }

            $this->attachmentRepository->delete($id);

            return ApiResponse::sendResponse([],'Attachment deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to delete attachment');
        }
    }
}