<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreCityRequest;
use App\Http\Resources\CityResource;
use App\Interfaces\ICityRepository;
use Illuminate\Http\Request;
use App\Models\TownshipModel;
use App\Models\CityModel;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;

class CityController extends RBACController
{
    protected $cityRepo;

    public function __construct(ICityRepository $cityRepo)
    {
        $this->cityRepo = $cityRepo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/city?lng=en 
    public function getCityByLng()
    {
        try {
            $lng = request()->query('lng');
            $cities = $this->cityRepo->getAll();
            
        if ($lng) {
            $mapped = $cities->map(function ($item) use ($lng) {
                return [
                    'id' => $item->id,
                    'code' => $item->code,
                    'township_id' => $item->township_id,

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
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve banners');
        }
    }

    public function index(Request $request)
    {
        $allCity = $request->query('q');
        if($allCity)
        {
            $all =$this->cityRepo->dropdownCity();
            return ApiResponse::sendResponse($all, 'City retrieved successfully'); 
        }
        $data = $this->cityRepo->getAll();


        return response()->json([
            'success' => true,
            'message' => 'Cities retrieved successfully',
            // 'current_page' => $data->currentPage(),
            // 'from'         => $data->firstItem(),
            // 'last_page'    => $data->lastPage(),
            // 'per_page'     => $data->perPage(),
            // 'to'           => $data->lastItem(),
            // 'total'        => $data->total(),
            'data' => $data->map(function ($item) {
                return [
                    'id' => $item->id,
                    'name_en' => $item->name_en,
                    'name_my' => $item->name_my,

                    'code' => $item->code,
                    'township_id' => $item->township_id,
                    'is_delete' => $item->is_delete,

                    'township' => $item->township ? [
                        'id' => $item->township->id,
                        'name_en' => $item->township->name_en,
                    ] : null,
                ];
            })
        ]);
    }

    public function show($id)
    {
        $city = $this->cityRepo->getById($id);

        if (!$city) {
            return response()->json([
                'success' => false,
                'message' => 'City not found'
            ], 404);
        }

        return response()->json([
            'success' => true,
            'data' => new CityResource($city)
        ]);
    }

    public function store(StoreCityRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        $data = $request->validated();

        $city = $this->cityRepo->create($data);

        return response()->json([
            'success' => true,
            'message' => 'City created successfully',
            'data' => new CityResource($city)
        ], 201);
    }

    public function update(StoreCityRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        $data = $request->validated();

        $cityModel = CityModel::find($id);

        if (!$cityModel) {
            return response()->json([
                'success' => false,
                'message' => 'City not found'
            ], 404);
        }

        $city = $this->cityRepo->update($id, $data);

        return response()->json([
            'success' => true,
            'message' => 'City updated successfully',
            'data' => new CityResource($city)
        ]);
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        $city = $this->cityRepo->delete($id);

        if (!$city['success']) {

            $status = $city['message'] === 'City not found'
                ? 404
                : 400;

            return response()->json([
                'success' => false,
                'message' => $city['message']
            ], $status);
        }

        return response()->json([
            'success' => true,
            'message' => $city['message']
        ], 200);
    }
}