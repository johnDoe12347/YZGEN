<?php

namespace App\Http\Controllers;
use App\Repositories\TagRepository;
use Illuminate\Http\Request;
use App\Http\Resources\TagDetailsResource;
use App\Interfaces\ITagRepository;

class TagController extends RBACController
{
    protected ITagRepository $tagRepository;

    public function __construct(ITagRepository $tagRepository)
    {
        $this->tagRepository = $tagRepository;
    }

    public function search(Request $request)
    {
        try {
            $keyword = $request->input('q');

            if (!$keyword) {
                return response()->json(['message' => 'Search keyword is required'], 400);
            }
            $tags = $this->tagRepository->searchByTag($keyword);
            return response()->json([
                'message' => 'Tags fetched successfully',
                'data' => TagDetailsResource::collection($tags)
            ]);

        } catch (\Exception $e) {
            return response()->json([
                'message' => 'Search failed',
                'error' => $e->getMessage()
            ], 500);
        }
    }
}