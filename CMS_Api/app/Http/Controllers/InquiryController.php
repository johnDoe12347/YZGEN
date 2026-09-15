<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IInquiryRepository;
use App\Http\Resources\InquiryResource;
use App\Http\Requests\InquiryCreateRequest;
use App\Http\Requests\InquiryUpdateRequest;
use Illuminate\Support\Facades\Cache;

class InquiryController extends RBACController
{
    protected IInquiryRepository $inquiry;

    public function __construct(IInquiryRepository $inquiry)
    {
        $this->inquiry = $inquiry;
    }

    public function index()
    {
        try {
            $departmentId = request()->query('department_id');
            $status       = request()->query('status');
            $subject      = request()->query('subject');

            $inquiries = $this->inquiry->getAll($departmentId, $status, $subject);

            return ApiResponse::sendResponse(InquiryResource::collection($inquiries)->resolve(),'Inquiries retrieved successfully' );

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve inquiries');
        }
    }

    public function show($id)
    {
        try {
            $inquiry = $this->inquiry->getById($id);

            if (!$inquiry) {
                return ApiResponse::sendResponseFailed([], 'Inquiry not found', 404);
            }

            return ApiResponse::sendResponse(new InquiryResource($inquiry),'Inquiry retrieved successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve inquiry');
        }
    }

    public function store(InquiryCreateRequest $request)
    {
        try {
            $data = $request->validated();
            $data['ip_address'] = $request->getClientIp();

            $inquiry = $this->inquiry->create($data);

            return ApiResponse::sendResponse(new InquiryResource($inquiry),'Inquiry created successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create inquiry');
        }
    }

    public function update(InquiryUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $inquiry = $this->inquiry->update($id, $request->validated());

            if (!$inquiry) {
                return ApiResponse::sendResponseFailed([], 'Inquiry not found', 404);
            }

            return ApiResponse::sendResponse(new InquiryResource($inquiry),'Inquiry updated successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update inquiry');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->inquiry->delete($id);

            if (!$deleted) {
                return ApiResponse::sendResponseFailed([], 'Inquiry not found', 404);
            }

            return ApiResponse::sendResponse([], 'Inquiry deleted successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete inquiry');
        }
    }
}