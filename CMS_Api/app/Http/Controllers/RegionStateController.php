<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreRegionStateRequest;
use App\Http\Resources\RegionStateResource;
use App\Interfaces\IRegionStateRepository;
use App\Models\RegionStateModel;
use Illuminate\Http\Request;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class RegionStateController extends RBACController
{
    protected $repo;

    public function __construct(IRegionStateRepository $repo)
    {
        $this->repo = $repo;
    }

    public function index(Request $request)
    {
        $lng = $request->query('lng');
        $allRegion =$request->query('q');
        if($allRegion)
        {
            $allregion =$this->repo->dropdownRegionState();
            return ApiResponse::sendResponse($allregion, 'RegionStates retrieved successfully'); 
        }
        $data = $this->repo->getAll();

        if ($lng) {
            $mapped = $data->map(function ($item) use ($lng) {
                return [
                    'id' => $item->id,
                    'order_no' => $item->order_no,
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
            'data' => $data->map(function ($item) {
                return [
                    new RegionStateResource($item)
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
                'message' => 'Region/State not found'
            ], 404);
        }

        return response()->json([
            'success' => true,
            'data' => new RegionStateResource($data)
        ]);
    }

    public function store(StoreRegionStateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        $data = $request->validated();
        $model = $this->repo->create($data);

        return response()->json([
            'success' => true,
            'message' => 'Region/State created successfully',
            'data' => new RegionStateResource($model)
        ], 201);
    }

    public function update(StoreRegionStateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        $data = $request->validated();

        $modelCheck = $this->repo->getById($id);

        if (!$modelCheck) {
            return response()->json([
                'success' => false,
                'message' => 'Region/State not found'
            ], 404);
        }

        $exists = RegionStateModel::where('is_delete', 0) 
            ->where(function ($q) use ($data) {

                $q->where('name_en', $data['name_en']);

                if (!empty($data['name_my'])) {
                    $q->orWhere('name_my', $data['name_my']);
                }

                $q->orWhere('order_no', $data['order_no']);
            })
            ->where('id', '!=', $id)
            ->exists();

        if ($exists) {
            return response()->json([
                'success' => false,
                'message' => 'Region name or order number already exists.'
            ], 409);
        }

        $model = $this->repo->update($id, $data);

        return response()->json([
            'success' => true,
            'message' => 'Region/State updated successfully',
            'data' => new RegionStateResource($model)
        ]);
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        $regionstate = $this->repo->delete($id);

        if (!$regionstate['success']) {

            $status = $regionstate['message'] === 'Region/State not found'
                ? 404
                : 400;

            return response()->json([
                'success' => false,
                'message' => $regionstate['message']
            ], $status);
        }

        return response()->json([
            'success' => true,
            'message' => $regionstate['message']
        ], 200);
    }
}