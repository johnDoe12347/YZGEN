<?php

namespace App\Http\Controllers;

use App\Http\Requests\FaqCreateRequest;
use App\Http\Requests\FaqUpdateRequest;
use App\Http\Resources\FaqResource;
use App\Interfaces\IFaqRepository;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class FaqController extends RBACController
{
    protected IFaqRepository $repo;

    public function __construct(IFaqRepository $repo)
    {
        $this->repo = $repo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/faq?lng=en 
    public function getFaqByLng()
    {
        try {
            $lng = request()->query('lng');
            $faq = $this->repo->getByLng($lng);
            return ApiResponse::sendResponse(FaqResource::collection($faq), 'Faqs (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Faqs');
        }
    }

    public function index()
    {
        try {
            $faqs = request()->query('q');
            if($faqs) {
                $Faqs = $this->repo->dropdownFaq();
                return ApiResponse::sendResponse($Faqs, 'Faqs retrieved successfully');
            }
            $Faqs = $this->repo->getAll();
            return ApiResponse::sendResponse( FaqResource::collection($Faqs), 'Faqs retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Faqs');
        }
    }

    public function store(FaqCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $data = $request->validated();

            $Faq = $this->repo->create($data);

            return ApiResponse::sendResponse(new FaqResource($Faq), 'Faq created successfully', 201);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create Faq');
        }
    }

    public function show($id)
    {
        try {
            $Faq = $this->repo->getById($id);

            if (!$Faq) {
                return ApiResponse::sendResponseFailed([], 'Faq not found', 404);
            }

            return ApiResponse::sendResponse(new FaqResource($Faq), 'Faq retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Faq');
        }
    }

    public function update(FaqUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $Faq = $this->repo->getById($id);
            if (!$Faq) {
                return ApiResponse::sendResponseFailed([], 'Faq not found', 404);
            }
            $data = $request->validated();
            $updatedFaq = $this->repo->update($id, $data);

            return ApiResponse::sendResponse(new FaqResource($updatedFaq), 'Faq updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update Faq');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $Faq = $this->repo->getById($id);

            if (!$Faq) {
                return ApiResponse::sendResponseFailed([], 'Faq not found', 404);
            }
            $this->repo->delete($id);
            return ApiResponse::sendResponse([], 'Faq deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete Faq');
        }
    }
}