<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\DistinctInterface;
use App\Interfaces\RegionStateInterface;
use App\Interfaces\TownshipInterface;

class TownshipController extends Controller
{
    protected $distinctRepo;
    protected $regionRepo;
    protected $townshipRepo;

    public function __construct(TownshipInterface $townshipRepo, DistinctInterface $distinctRepo, RegionStateInterface $regionRepo)
    {
        $this->distinctRepo = $distinctRepo;
        $this->regionRepo = $regionRepo;
        $this->townshipRepo = $townshipRepo;
    }

    public function index(Request $request)
    {
        $townships = $this->townshipRepo->filterTownships($request);

        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();

        return view('townships.index', compact('townships', 'regions', 'distincts'));
    }


    public function create()
    {
        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        return view('townships.create', compact('regions', 'distincts'));
    }

    public function store(Request $request)
    {
        $request->validate([
            'regions_state_id' => 'required|exists:regions_states,id',
            'distinct_id' => 'required|exists:distincts,id',
            'township_name' => 'required|string|max:255|unique:townships,township_name',
        ]);
        $this->townshipRepo->create(
            $request->only(['township_name', 'distinct_id'])
        );
        return redirect()->route('townships.index')->with('success', __('localizationkeys.TownshipCreatedSuccessfully'));
    }

    public function edit($id)
    {
        $township = $this->townshipRepo->find($id);
        $regions = $this->regionRepo->all();
        $distincts = $this->distinctRepo->all();
        return view('townships.edit', compact('township', 'distincts', 'regions'));
    }

    public function getByDistinct(Request $request)
    {
        $township = $this->townshipRepo->getByDistinct($request->distinct_id);
        return response()->json($township);
    }

    public function update(Request $request, $id)
    {
        $request->validate([
            'township_name' => 'required|string|max:255|unique:townships,township_name,' . $id,
            'distinct_id' => 'required|exists:distincts,id',
        ]);

        $this->townshipRepo->update(
            $id,
            $request->only(['township_name', 'distinct_id'])
        );
        return redirect()->route('townships.index')->with('success', __('localizationkeys.TownshipUpdatedSuccessfully'));
    }

    public function destroy($id)
    {
        $this->townshipRepo->delete($id);
        return redirect()->route('townships.index')->with('success', __('localizationkeys.TownshipDeletedSuccessfully'));
    }
}
