<?php

namespace App\Http\Controllers;

use App\Interfaces\SchoolLocationInterface;
use Illuminate\Http\Request;

class SchoolLocationController extends Controller
{
    protected $schoolLocation;

    public function __construct(SchoolLocationInterface $schoolLocation)
    {
        $this->schoolLocation = $schoolLocation;
    }

    public function index()
    {
        $schoolLocations = $this->schoolLocation->all();

        return view('schoolLocations.index', compact('schoolLocations'));
    }

    public function create()
    {
        return view('schoolLocations.create');
    }

    public function store(Request $request)
    {
        $validated = $request->validate([
            'school_name' => 'required|string|max:255',
            'school_open_time' => 'required',
            'school_close_time' => 'required',
            'latitude' => 'required|numeric',
            'longitude' => 'required|numeric',
            'allowed_radius' => 'required|numeric',
            'late_after' => 'required',
            'early_out_before' => 'required',
        ]);

        $this->schoolLocation->create($validated);

        return redirect()
            ->route('schoolLocations.index')
            ->with('success', 'School Location Created Successfully');
    }

    public function edit($id)
    {
        $schoolLocation = $this->schoolLocation->find($id);

        return view('schoolLocations.edit', compact('schoolLocation'));
    }

    public function update(Request $request, $id)
    {
        $validated = $request->validate([
            'school_name' => 'required|string|max:255',
            'school_open_time' => 'required',
            'school_close_time' => 'required',
            'latitude' => 'required|numeric',
            'longitude' => 'required|numeric',
            'allowed_radius' => 'required|numeric',
            'late_after' => 'required',
            'early_out_before' => 'required',
        ]);

        $this->schoolLocation->update($id, $validated);

        return redirect()
            ->route('schoolLocations.index')
            ->with('success', 'School Location Updated Successfully');
    }

    public function destroy($id)
    {
        $this->schoolLocation->delete($id);

        return redirect()
            ->route('schoolLocations.index')
            ->with('success', 'School Location Deleted Successfully');
    }
}