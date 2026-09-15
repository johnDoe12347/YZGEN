<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Interfaces\RegionStateInterface;
use App\Providers\RouteServiceProvider;

class RegionStateController extends Controller
{
    protected $regionRepo;

    public function __construct(RegionStateInterface $regionRepo)
    {
        $this->regionRepo = $regionRepo;
    }

    public function index(Request $request)
    {
        $regions = $this->regionRepo->paginate(10); // 10 per page

        return view("regionstates.index", compact("regions"));
    }

    public function create()
    {
        return view("regionstates.create");
    }

    public function store(Request $request)
    {
        $request->validate([
            'region_state_name' => [
                'required',
                'string',
                'max:255',
                'unique:regions_states,region_state_name',
            ],
            'order_no' => [
                'required',
                'integer',
                'unique:regions_states,order_no',
            ],
        ]);

        $this->regionRepo->create($request->only(['region_state_name', 'order_no']));

        return redirect()->route('regionstates.index')
            ->with('success', __('localizationkeys.RegionStateCreatedSuccessfully'));
    }

    public function edit($id)
    {
        $regionstates = $this->regionRepo->find($id);

        return view('regionstates.edit', compact('regionstates'));
    }

    public function update(Request $request, $id)
    {
        $request->validate([
            'region_state_name' => [
                'required',
                'string',
                'max:255',
                'unique:regions_states,region_state_name,' . $id,
            ],
            'order_no' => [
                'required',
                'integer',
                'unique:regions_states,order_no,' . $id,
            ],
        ]);

        $this->regionRepo->update($id, $request->only(['region_state_name', 'order_no']));

        return redirect()->route('regionstates.index')
            ->with('success', __('localizationkeys.RegionStateUpdatedSuccessfully'));
    }

    public function destroy($id)
    {
        $this->regionRepo->delete($id);

        return redirect()->route('regionstates.index')
            ->with('success', __('localizationkeys.RegionStateDeletedSuccessfully'));
    }
}
