<?php

namespace App\Repositories;

use App\Models\SchoolInfo;
use App\Interfaces\SchoolInfoInterface;
use Illuminate\Support\Facades\Auth;

class SchoolInfoRepository implements SchoolInfoInterface
{
    public function all()
    {
        return SchoolInfo::with(['regionState', 'city', 'township'])->get();
    }

    public function find($id)
    {
        return SchoolInfo::with(['regionState', 'city', 'township'])->findOrFail($id);
    }

    public function create(array $data)
    {
        $data['is_approved'] = '1';
        return SchoolInfo::create($data);
    }

    public function update($id, array $data)
    {
        $school = SchoolInfo::findOrFail($id);
        $school->update($data);
        return $school;
    }

    public function delete($id)
    {
        $school = SchoolInfo::findOrFail($id);
        return $school->delete();
    }

    public function filterOrganizations($request, $paginate = true)
    {
        $query = SchoolInfo::with(['regionState', 'city', 'township', 'distinct'])->where('is_inactive', 0);
        if (Auth::check() && Auth::user()->role === 'DistinctUserRole') {
            $query->where('distinct_id', Auth::user()->distinct_geo);
        } else if (Auth::check() && Auth::user()->role === 'TownshipUserRole') {
            $query->where('distinct_id', Auth::user()->distinct_geo)->where('township_id', Auth::user()->township_id);
        }
        // Filter by school organization
        if ($request->filled('school_organization')) {
            $query->where('school_organization', $request->school_organization);
        }
        // Search by school name
        if ($request->filled('search')) {
            $query->where('school_name', 'like', '%' . $request->search . '%');
        }
        // Filter by region state
        if ($request->filled('region')) {
            $query->where('regions_state_id', $request->region);
        }
        $query->orderBy('id', 'ASC');
        // If paginate flag true → for index
        if ($paginate) {
            return $query->paginate(10)->appends($request->query());
        }
        // If paginate false → for print
        return $query->get();
    }

    public function getinactiveSchool($request)
    {    
        $query = SchoolInfo::where('is_inactive', 1)->orderby('id','ASC');
        
        if (!empty($request->school_organization)) {
            $query->where('school_organization', $request->school_organization);
        }
        return $query->get(); 
    }
}
