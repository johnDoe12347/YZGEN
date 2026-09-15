<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IDocumentRepository;
use App\Http\Resources\DocumentResource;
use App\Http\Requests\DocumentCreateRequest;
use App\Http\Requests\DocumentUpdateRequest;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Cache;

class DocumentController extends RBACController
{
    protected IDocumentRepository $document;

    public function __construct(IDocumentRepository $document)
    {
        $this->document = $document;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/document?lng=en 
    public function getDocumentByLng()
    {
        try {
            $lng = request()->query('lng');
            $document = $this->document->getByLng($lng);
            return ApiResponse::sendResponse(DocumentResource::collection($document), 'Documents (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Documents');
        }
    }

    public function index(Request $request)
    {
        try {

            $lng = request()->query('lng');
            if($lng) {
                $document = $this->document->getByLng($lng);
                return ApiResponse::sendResponse(DocumentResource::collection($document), 'Documents retrieved successfully');
            }

            $departmentId = $request->department_id;
            $categoryId   = $request->category_id;

            $documents = $this->document->getAll($departmentId,$categoryId);

            return ApiResponse::sendResponse(DocumentResource::collection($documents)->resolve(),'Documents retrieved successfully');

        } catch (\Exception $e) {

            return ApiResponse::sendResponseFailed([],'Failed to retrieve documents');
        }
    }

    public function show($id)
    {
        try {
            $document = $this->document->getById($id);
            return ApiResponse::sendResponse(new DocumentResource($document),'Document retrieved successfully');

        } catch (\Exception $e) {

            return ApiResponse::sendResponseFailed([],'Document not found');
        }
    }

    public function store(DocumentCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush(); 
        try {

            $data = $request->validated();

            if ($request->hasFile('file_path')) {

                $file = $request->file('file_path');
                $path = $file->store('documents/pdfs', 'public');

                $data['file_path'] = $path;      
                $data['file_size'] = $file->getSize(); 
            }
            if( $request->hasFile('featured_mobile_image')) {
                $mobileImage = $request->file('featured_mobile_image');
                $mobileImagePath = $mobileImage->store('documents/mobile_images', 'public');
                $data['featured_mobile_image'] = $mobileImagePath;
            }
            if( $request->hasFile('featured_desktop_image')) {
                $desktopImage = $request->file('featured_desktop_image');
                $desktopImagePath = $desktopImage->store('documents/desktop_images', 'public');
                $data['featured_desktop_image'] = $desktopImagePath;
            }
            $document = $this->document->create($data);
            return ApiResponse::sendResponse(new DocumentResource($document),'Document created successfully');

        } catch (\Exception $e) {
            
            return ApiResponse::sendResponseFailed([],'Failed to create document');
        }
    }

    public function update(DocumentUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {

            $document = $this->document->getById($id);

            if (!$document) {
                return ApiResponse::sendResponseFailed([], 'Document not found', 404);
            }

            $data = $request->validated();

            if ($request->hasFile('file_path')) {

                $file = $request->file('file_path');
                $path = $file->store('documents/pdfs', 'public');

                $data['file_path'] = $path;
                $data['file_size'] = $file->getSize();
            }

            if( $request->hasFile('featured_mobile_image')) {
                $mobileImage = $request->file('featured_mobile_image');
                $mobileImagePath = $mobileImage->store('documents/mobile_images', 'public');
                $data['featured_mobile_image'] = $mobileImagePath;
            }

            if( $request->hasFile('featured_desktop_image')) {
                $desktopImage = $request->file('featured_desktop_image');
                $desktopImagePath = $desktopImage->store('documents/desktop_images', 'public');
                $data['featured_desktop_image'] = $desktopImagePath;
            }

            $updated = $this->document->update($id, $data);

            return ApiResponse::sendResponse(new DocumentResource($updated), 'Document updated successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update document');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->document->delete($id);

            if (!$deleted) {
                return ApiResponse::sendResponseFailed([],'Document not found',404);
            }

            return ApiResponse::sendResponse([],'Document deleted successfully');

        } catch (\Exception $e) {

            return ApiResponse::sendResponseFailed([],'Failed to delete document');
        }
    }
}