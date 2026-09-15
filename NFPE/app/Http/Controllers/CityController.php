<?php

namespace App\Http\Controllers;

use App\Interfaces\DistinctInterface;
use App\Interfaces\RegionStateInterface;
use App\Interfaces\TownshipInterface;
use App\Interfaces\CityInterface;
use Illuminate\Http\Request;

class CityController extends Controller
{
    protected $distinctRepo;
    protected $regionRepo;
    protected $townshipRepo;
    protected $cityRepo;

    public function __construct(CityInterface $cityRepo, TownshipInterface $townshipRepo, DistinctInterface $distinctRepo, RegionStateInterface $regionRepo)
    {
        $this->distinctRepo = $distinctRepo;
        $this->regionRepo = $regionRepo;
        $this->townshipRepo = $townshipRepo;
        $this->cityRepo = $cityRepo;
    }
    public function index()
    {
        $cities = $this->cityRepo->paginate(10);
        return view('cities.index', compact('cities'));
    }

    public function create()
    {
        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        $townships = $this->townshipRepo->all();
        return view('cities.create', compact('regions', 'distincts', 'townships'));
    }
    public function getByTownship($township_id)
    {
        $city = $this->cityRepo->getByTownship($township_id);

        return response()->json($city);
    }

    public function store(Request $request)
    {
        $request->validate([
            'city_name' => 'required|string|max:255|unique:cities,city_name',
            'township_id' => 'required|exists:townships,id',
        ]);
        $this->cityRepo->create(
            $request->only(['city_name', 'township_id'])
        );
        return redirect()->route('cities.index')->with('success', __('localizationkeys.CityCreatedSuccessfully'));
    }

    public function edit($id)
    {
        $townships = $this->townshipRepo->all();
        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        $city = $this->cityRepo->find($id);
        return view('cities.edit', compact('townships', 'distincts', 'regions', 'city'));
    }

    public function update(Request $request, $id)
    {
        $request->validate([
            'city_name' => 'required|string|max:255|unique:cities,city_name,' . $id,
            'township_id' => 'required|exists:townships,id',
        ]);

        $this->cityRepo->update(
            $id,
            $request->only(['city_name', 'township_id'])
        );
        return redirect()->route('cities.index')->with('success', __('localizationkeys.CityUpdatedSuccessfully'));
    }

    public function destroy($id)
    {
        $this->cityRepo->delete($id);
        return redirect()->route('cities.index')->with('success', __('localizationkeys.CityDeletedSuccessfully'));
    }
}
