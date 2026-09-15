<?php

namespace App\Http\Controllers;

use App\Interfaces\SchoolAssetInterface;
use Illuminate\Http\Request;

class SchoolAssetController extends Controller
{
    protected $schoolAssetRepo;

    public function __construct(SchoolAssetInterface $schoolAssetRepo)
    {
        $this->schoolAssetRepo = $schoolAssetRepo;
    }

    // Show all school assets (web view)
    public function index()
    {
        $assets = $this->schoolAssetRepo->paginate(10);
        return view('schoolassets.index', compact('assets'));
    }

    // Show create form
    public function create()
    {
        return view('schoolassets.create');
    }

    // Store a new school asset (web)
    public function store(\App\Http\Requests\StoreSchoolAssetRequest $request)
    {
        $this->schoolAssetRepo->create($request->validated());
        return redirect()->route('schoolassets.index')->with('success', 'Asset created successfully.');
    }

    // Show a single asset (web view)
    public function show($id)
    {
        $asset = $this->schoolAssetRepo->find($id);
        return view('schoolassets.show', compact('asset'));
    }

    // Show edit form
    public function edit($id)
    {
        $asset = $this->schoolAssetRepo->find($id);
        return view('schoolassets.edit', compact('asset'));
    }

    // Update a school asset (web)
    public function update(\App\Http\Requests\UpdateSchoolAssetRequest $request, $id)
    {
        $this->schoolAssetRepo->update($id, $request->validated());
        return redirect()->route('schoolassets.index')->with('success', 'Asset updated successfully.');
    }

    // Delete a school asset (web)
    public function destroy($id)
    {
        $this->schoolAssetRepo->delete($id);
        return redirect()->route('schoolassets.index')->with('success', 'Asset deleted successfully.');
    }
}
