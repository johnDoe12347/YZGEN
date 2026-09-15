<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreDistinctRequest;
use App\Http\Resources\DistinctResource;
use App\Interfaces\IDistinctRepository;
use App\Models\DistinctModel;
use App\Models\RegionStateModel;
use Illuminate\Http\Request;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class DistinctController extends RBACController
{
    protected $repo;

    public function __construct(IDistinctRepository $repo)
    {
        $this->repo = $repo;
    }

    public function index(Request $request)
    {
        // $lng = $request->query('lng');
        $allDistinct = $request->query('q');
        if($allDistinct)
        {
            $all =$this->repo->dropdownDistinct();
            return ApiResponse::sendResponse($all, 'Distincts retrieved successfully'); 
        }
        $data = $this->repo->getAll();

        // FRONTEND MODE
        // if ($lng) {

        //     $mapped = $data->map(function ($item) use ($lng) {

        //         return [
        //             'id' => $item->id,
        //             'order_no' => $item->order_no,

        //             'name' => match ($lng) {
        //                 'my' => $item->name_my,
        //                 default => $item->name_en,
        //             }
        //         ];
        //     });

        //     return response()->json([
        //         'success' => true,
        //         'data' => $mapped
        //     ]);
        // }

        return response()->json([
            'success' => true,
            'data' => $data->map(function ($item) {

                return [
                    'id' => $item->id,

                    'name_en' => $item->name_en,
                    'name_my' => $item->name_my,

                    'order_no' => $item->order_no,

                    'regions_state_id' => $item->regions_state_id,

                    'is_delete' => $item->is_delete,

                    'region_state' => $item->regionState ? [
                        'id' => $item->regionState->id,
                        'name_en' => $item->regionState->name_en,
                        'name_my' => $item->regionState->name_my,
                    ] : null,

                    'created_at' => $item->created_at,
                    'updated_at' => $item->updated_at,
                ];
            })
        ]);
    }

    public function show($id)
    {
        $data = $this->repo->getById($id);

        if (!$data) {

            return response()->json([
                'success' => false,
                'message' => 'Distinct not found'
            ], 404);
        }

        return response()->json([
            'success' => true,
            'data' => new DistinctResource($data)
        ]);
    }

    public function store(StoreDistinctRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        $data = $request->validated();

        // CHECK REGION EXISTS
        $regionExists = RegionStateModel::where('id', $data['regions_state_id'])->exists();

        if (!$regionExists) {

            return response()->json([
                'success' => false,
                'message' => 'Region/State does not exist.'
            ], 404);
        }

        // DUPLICATE CHECK INSIDE SAME REGION
        $exists = DistinctModel::where(function ($q) use ($data) {

                $q->where('name_en', $data['name_en'])

                  ->orWhere('name_my', $data['name_my'])

                  ->orWhere('order_no', $data['order_no']);
            })
            ->where('regions_state_id', $data['regions_state_id'])
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {

            return response()->json([
                'success' => false,
                'message' => 'Distinct name or order number already exists in this region.'
            ], 409);
        }

        // DEFAULT VALUE
        $data['is_delete'] = $data['is_delete'] ?? 0;

        $model = $this->repo->create($data);

        return response()->json([
            'success' => true,
            'message' => 'Distinct created successfully',
            'data' => new DistinctResource($model)
        ], 201);
    }

    public function update(StoreDistinctRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        $data = $request->validated();

        $modelCheck = $this->repo->getById($id);

        if (!$modelCheck) {

            return response()->json([
                'success' => false,
                'message' => 'Distinct not found'
            ], 404);
        }

        // CHECK REGION EXISTS
        $regionExists = RegionStateModel::where('id', $data['regions_state_id'])->exists();

        if (!$regionExists) {

            return response()->json([
                'success' => false,
                'message' => 'Region/State does not exist.'
            ], 404);
        }

        // DUPLICATE CHECK
        $exists = DistinctModel::where(function ($q) use ($data) {

                $q->where('name_en', $data['name_en'])

                  ->orWhere('name_my', $data['name_my'])

                  ->orWhere('order_no', $data['order_no']);
            })
            ->where('regions_state_id', $data['regions_state_id'])
            ->where('id', '!=', $id)
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {

            return response()->json([
                'success' => false,
                'message' => 'Distinct name or order number already exists in this region.'
            ], 409);
        }

        $model = $this->repo->update($id, $data);

        return response()->json([
            'success' => true,
            'message' => 'Distinct updated successfully',
            'data' => new DistinctResource($model)
        ]);
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        $distinct = $this->repo->delete($id);

        if (!$distinct['success']) {

            $status = $distinct['message'] === 'District not found'
                ? 404
                : 400;

            return response()->json([
                'success' => false,
                'message' => $distinct['message']
            ], $status);
        }

        return response()->json([
            'success' => true,
            'message' => $distinct['message']
        ], 200);
    }
}