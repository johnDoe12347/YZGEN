<?php

namespace App\Http\Controllers;

use App\Models\PersonalType;
use Illuminate\Http\Request;

class PersonalTypeController extends Controller
{
    public function index()
    {
        $personalTypes = PersonalType::paginate(10);
        return view('personalType.index', compact('personalTypes'));
    }

    public function create()
    {
        return view('personalType.create');
    }

    public function store(Request $request)
    {
        $request->validate([
            'personal_type_name' => 'required|string',
            'personal_type_category' => 'required|string',
        ]);

        PersonalType::create($request->all());

        return redirect()->route('personal-types.index')
            ->with('success', 'Personal Type created successfully.');
    }

    public function edit(PersonalType $personalType)
    {
        return view('personalType.edit', compact('personalType'));
    }

    public function update(Request $request, PersonalType $personalType)
    {
        $request->validate([
            'personal_type_name' => 'required|string|max:255',
            'personal_type_category' => 'required|string|max:255',
        ]);

        $personalType->update($request->all());

        return redirect()->route('personal-types.index')
            ->with('success', 'Personal Type updated successfully.');
    }
    public function destroy(PersonalType $personalType)
    {
        $personalType->delete();

        return redirect()->route('personal-types.index')
            ->with('success', 'Personal Type deleted successfully.');
    }
}
