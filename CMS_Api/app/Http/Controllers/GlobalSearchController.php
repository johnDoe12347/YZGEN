<?php

namespace App\Http\Controllers;

use App\Http\Resources\BannerResource;
use App\Http\Resources\BranchResource;
use App\Http\Resources\CategoryResource;
use App\Http\Resources\DocumentResource;
use App\Http\Resources\FaqResource;
use App\Http\Resources\JobCareerResource;
use App\Http\Resources\PageResource;
use App\Http\Resources\PostResource;
use App\Http\Resources\TagDetailsResource;
use App\Interfaces\IGlobalSearchRepository;
use App\Responses\ApiResponse;
use Illuminate\Http\Request;

class GlobalSearchController extends RBACController
{
    protected IGlobalSearchRepository $searchRepository;

    public function __construct(IGlobalSearchRepository $searchRepository)
    {
        $this->searchRepository = $searchRepository;
    }

    public function search(Request $request)
    {
        $keyword = trim($request->query('q', ''));
        $type = $request->query('type');
        $lng = $request->query('lng');

        if ($keyword === '') {
            return ApiResponse::sendResponseFailed([], 'Search keyword is required', 400);
        }

        try {
            $results = $this->searchRepository->search($keyword, $lng, $type);
            
            $formatted = [
                'pages' => PageResource::collection($results['pages']),
                'posts' => PostResource::collection($results['posts']),
                'categories' => CategoryResource::collection($results['categories']),
                'tags' => TagDetailsResource::collection($results['tags']),
                'documents' => DocumentResource::collection($results['documents']),
                'job_careers' => JobCareerResource::collection($results['job_careers']),
                'branches' => BranchResource::collection($results['branches']),
                'banners' => BannerResource::collection($results['banners']),
                'faqs' => FaqResource::collection($results['faqs']),
            ];

            return ApiResponse::sendResponse($formatted, 'Search results retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Global search failed');
        }
    }
}
