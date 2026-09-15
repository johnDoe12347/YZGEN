<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\DistinctInterface;
use App\Interfaces\RegionStateInterface;
use App\Models\Township;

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
            'distinct_name' => 'required|string|max:255|unique:distincts,distinct_name',
            'regions_state_id' => 'required|exists:regions_states,id',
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
        $request->validate([
            'distinct_name' => "required|string|max:255|unique:distincts,distinct_name,$id",
            // 'order_no' => "required|integer|unique:distincts,order_no,$id",
            'regions_state_id' => 'required|exists:regions_states,id',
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
        $exists = Township::where('distinct_id', $id)->exists();
        if ($exists) {
            return redirect()->route('distincts.index')
                ->with('error', __('localizationkeys.CannotDeleteDistinctWithAssociatedTownships'));
        }
        $this->distinctRepo->delete($id);
        return redirect()->route('distincts.index')
            ->with('success', __('localizationkeys.DistinctDeletedSuccessfully'));
    }
}
