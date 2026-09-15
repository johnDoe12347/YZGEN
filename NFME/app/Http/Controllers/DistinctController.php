<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\DistinctInterface;
use App\Interfaces\RegionStateInterface;
use Illuminate\Validation\Rule;

class DistinctController extends Controller
{
    protected $distinctRepo;
    protected $regionRepo;

    public function __construct(DistinctInterface $distinctRepo, RegionStateInterface $regionRepo)
    {
        $this->distinctRepo = $distinctRepo;
        $this->regionRepo = $regionRepo;
    }

    public function index(Request $request)
    {
        // Filtered distincts
        $distincts = $this->distinctRepo->filterRegions($request);

        // All regions for dropdown
        $regions = $this->regionRepo->all();

        return view("distincts.index", compact("distincts", "regions"));
    }


    public function create()
    {
        $regions = $this->regionRepo->all();
        return view("distincts.create", compact("regions"));
    }

    public function store(Request $request)
    {
        $request->validate([
            'distinct_name' => [
                'required',
                'string',
                'max:255',
                Rule::unique('distincts')->where(function ($query) use ($request) {
                    return $query->where('regions_state_id', $request->regions_state_id);
                }),
            ],
            'regions_state_id' => 'required|exists:regions_states,id',
        ],
        [
            'regions_state_id.required' => __('localizationkeys.PleaseSelectRegionState'),
            'distinct_name.unique' => __('localizationkeys.DistinctAlreadyExistsInRegion'),
        ]);

        $this->distinctRepo->create(
            $request->only(['distinct_name', 'regions_state_id'])
        );

        return redirect()->route('distincts.index')
            ->with('success', __('localizationkeys.DistinctCreatedSuccessfully'));
    }

    public function getByRegion($region_id)
    {
        $distincts = $this->distinctRepo->getByRegion($region_id);

        return response()->json($distincts);
    }

    public function edit($id)
    {
        $distincts = $this->distinctRepo->find($id);
        $regions = $this->regionRepo->all();
        return view('distincts.edit', compact('distincts', 'regions'));
    }

    public function update(Request $request, $id)
    {
        $request->validate(
        [
            'distinct_name' => [
                'required',
                'string',
                'max:255',
                Rule::unique('distincts')
                    ->where(function ($query) use ($request) {
                        return $query->where('regions_state_id', $request->regions_state_id);
                    })
                    ->ignore($id),
            ],
            'regions_state_id' => 'required|exists:regions_states,id',
        ],
        [
            'regions_state_id.required' => __('localizationkeys.PleaseSelectRegionState'),
            'distinct_name.unique' => __('localizationkeys.DistinctAlreadyExistsInRegion'),
        ]);

        $this->distinctRepo->update(
            $id,
            $request->only(['distinct_name', 'regions_state_id'])
        );

        return redirect()->route('distincts.index')
            ->with('success', __('localizationkeys.DistinctUpdatedSuccessfully'));
    }

    public function destroy($id)
    {
        $this->distinctRepo->delete($id);

        return redirect()->route('distincts.index')
            ->with('success', __('localizationkeys.DistinctDeletedSuccessfully'));
    }
}
