<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreTownshipRequest;
use App\Http\Resources\TownshipResource;
use App\Interfaces\ITownshipRepository;
use App\Models\DistinctModel;
use App\Models\TownshipModel;
use Illuminate\Http\Request;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class TownshipController extends RBACController
{
    protected $repo;

    public function __construct(ITownshipRepository $repo)
    {
        $this->repo = $repo;
    }

    public function index(Request $request)
    {
        $lng = $request->query('lng');
        $allTownship = $request->query('q');
        if($allTownship)
        {
            $alltownship =$this->repo->dropdownTownship();
            return ApiResponse::sendResponse($alltownship, 'Townships retrieved successfully'); 
        }

        $data = $this->repo->getAll();
        if ($lng) {
            $mapped = $data->map(function ($item) use ($lng) {
                return [
                    'id' => $item->id,
                    'distinct_id' => $item->distinct_id,

                    'name' => match ($lng) {
                        'my' => $item->name_my,
                        default => $item->name_en,
                    }
                ];
            });

            return response()->json([
                'success' => true,
                'data' => $mapped
            ]);
        }

        return response()->json([
            'success' => true,
            'message' => 'Townships retrieved successfully',
            'data' => $data->map(function ($item) {
                return [
                    'id' => $item->id,
                    'name_en' => $item->name_en,
                    'name_my' => $item->name_my,

                    'distinct_id' => $item->distinct_id,
                    'is_delete' => $item->is_delete,

                    'distinct' => $item->distinct ? [
                        'id' => $item->distinct->id,
                        'name_en' => $item->distinct->name_en,
                        'name_my' => $item->distinct->name_my,
                    ] : null,
                ];
            }),
            
        ]);
    }

    public function show($id)
    {
        $data = $this->repo->getById($id);

        if (!$data) {
            return response()->json([
                'success' => false,
                'message' => 'Township not found'
            ], 404);
        }

        return response()->json([
            'success' => true,
            'data' => new TownshipResource($data)
        ]);
    }

    public function store(StoreTownshipRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        $data = $request->validated();

        $township = $this->repo->create($data);

        return response()->json([
            'success' => true,
            'message' => 'Township created successfully',
            'data' => new TownshipResource($township)
        ], 201);
    }

    public function update(StoreTownshipRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        $data = $request->validated();

        $model = TownshipModel::find($id);

        if (!$model) {
            return response()->json([
                'success' => false,
                'message' => 'Township not found'
            ], 404);
        }

        $updated = $this->repo->update($id, $data);

        return response()->json([
            'success' => true,
            'message' => 'Township updated successfully',
            'data' => new TownshipResource($updated)
        ]);
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        $result = $this->repo->delete($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Township not found'
                ? 404
                : 400;

            return response()->json([
                'success' => false,
                'message' => $result['message']
            ], $status);
        }

        return response()->json([
            'success' => true,
            'message' => $result['message']
        ], 200);
    }
}