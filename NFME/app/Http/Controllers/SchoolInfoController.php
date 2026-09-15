<?php

namespace App\Http\Controllers;

use App\Models\City;
use App\Models\Township;
use App\Models\RegionState;
use Illuminate\Http\Request;
use App\Interfaces\SchoolInfoInterface;
use App\Models\Distinct;
use Illuminate\Database\QueryException;
use Maatwebsite\Excel\Facades\Excel;
use App\Exports\CampExport;
use App\Models\SchoolInfo;
use App\Traits\SchoolSession as TraitsSchoolSession;
use App\Exports\ReportInactiveCampExcel;
use App\Helpers\NumberHelper;
use Carbon\Carbon;
use Illuminate\Support\Facades\Auth;

class SchoolInfoController extends Controller
{
    protected $schoolInfos;
    use TraitsSchoolSession;
    public function __construct(SchoolInfoInterface $schoolInfos)
    {
        $this->schoolInfos = $schoolInfos;
    }

    public function index(Request $request)
    {
        $schools = $this->schoolInfos->filterOrganizations($request, true);
        $regions = RegionState::all();
        return view('schoolInfo.index', compact('schools','regions'));
    }

    // Form to create new school
    public function create()
    {
        $cities = City::all();
        $townships = Township::all();
        $regions = RegionState::all();
        $distincts = Distinct::all();

        return view('schoolInfo.create', compact('cities', 'townships', 'regions', 'distincts'));
    }

    public function print(Request $request)
    {
        $schools = $this->schoolInfos->filterOrganizations($request, false);
        $regions = RegionState::all();
        return view('schoolInfo.print', compact('schools','regions'));
    }

    // Store new school
    public function store(Request $request)
    {
        $request->validate([
            'school_name'       => 'required|string',
            'school_level'      => 'nullable|string',
            'school_organization' => 'required|string',
            'contact_phone_no'  => 'nullable|string',
            'contact_email'     => 'nullable|email',
            'regions_state_id'  => 'required|exists:regions_states,id',
            'distinct_id'       => 'required|exists:distincts,id',
            'township_id'       => 'required|exists:townships,id',
            'city_id'           => 'nullable|exists:cities,id',
            'address_detail'    => 'required|string',
        ]);
        try {
            $this->schoolInfos->create($request->all());
            return redirect()->route('school-infos.index')->with('success', __('localizationkeys.SchoolInfoCreateSuccessfully'));
        } catch (QueryException $e) {
            return redirect()->back()->with('error', __('localizationkeys.Campdublicatemsg'))
             ->withInput();
        }
    }
    public function getDistinctsByRegion(Request $request)
    {
        $regionId = $request->region_id;
        if (!$regionId) {
            return response()->json([]);
        }
        $distincts = Distinct::where('regions_state_id', $regionId)->get();
        // dd($distincts);
        return response()->json($distincts);
    }

    //township by distinct
    public function getTownshipsByDistinct(Request $request)
    {
        $distinctId = $request->distinct_id;
        if (!$distinctId) {
            return response()->json([]);
        }
        $townships = Township::where('distinct_id', $distinctId)->get();
        // dd($townships);
        return response()->json($townships);
    }
    public function getCitiesByTownship(Request $request)
    {
        $townshipId = $request->township_id;
        if (!$townshipId) {
            return response()->json([]);
        }
        $cities = City::where('township_id', $townshipId)->get();
        // dd($cities);
        return response()->json($cities);
    }

    // Edit page
    public function edit($id)
    {
        $school = $this->schoolInfos->find($id);
        $cities = City::all();
        $townships = Township::all();
        $regions = RegionState::all();

        return view('schoolInfo.edit', compact('school', 'cities', 'townships', 'regions'));
    }

    // Update school
    public function update(Request $request, $id)
    {
        $request->validate([
            'school_name'       => 'required|string',
            'school_level'      => 'nullable|string',
            'school_organization' => 'required|string',
            'contact_phone_no'  => 'nullable|string',
            'contact_email'     => 'nullable|email',
            'regions_state_id'  => 'required|exists:regions_states,id',
            'city_id'           => 'nullable',
            'distinct_id'       => 'required|exists:distincts,id',
            'township_id'       => 'required|exists:townships,id',
            'address_detail'    => 'required|string',
        ]);

        $this->schoolInfos->update($id, $request->all());

        return redirect()->route('school-infos.index')
            ->with('success',  __('localizationkeys.SchoolInfoUpdatedSuccessfully'));
    }

    // Delete school
    public function destroy($id)
    {
        try {
            $this->schoolInfos->delete($id);

            return redirect()->route('school-infos.index')
                ->with('success', __('localizationkeys.SchoolInfoDeletedSuccessfully'));

        } catch (QueryException $e) {
            return redirect()->back()->with('error','This Camp cannot be deleted because it is currently used by students.');
        }
    }

    public function campExport(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();

        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name');

        if (app()->getLocale() == 'mm') {
            $session_year = NumberHelper::ConvertNoEngToMm($current_school_session_name);
        } else {
            $session_year = $current_school_session_name;
        }
        $query = SchoolInfo::with([
            'regionState',
            'distinct',
            'township',
            'city'
        ])->where('is_inactive', 0);
        if (Auth::check() && Auth::user()->role === 'DistinctUserRole') {
            $query->where('distinct_id', Auth::user()->distinct_geo);
        } else if (Auth::check() && Auth::user()->role === 'TownshipUserRole') {
            $query->where('township_id', Auth::user()->township_id);
        }
        if ($request->filled('school_organization')) {
            $query->where('school_organization', $request->school_organization);
        }
        if ($request->filled('region')) {
            $query->whereHas('regionState', function ($q) use ($request) {
                $q->where('id', $request->region);
            });
        }
        if ($request->filled('search')) {
            $query->where('school_name', 'like', '%' . $request->search . '%');
        }
        $camps = $query->get();
        return Excel::download(
            new CampExport($camps, $session_year),
            'camp_students.xlsx'
        );
    }

    public function inactiveSchoolList(Request $request,$isprint =false)
    {
        $query = SchoolInfo::where('is_inactive', 1);

        // filter by organization
        if ($request->school_organization) {
            $query->where('school_organization', $request->school_organization);
        }

        // optional: filter by region
        if ($request->region) {
            $query->where('region_state_id', $request->region);
        }

        $schools = $query->with(['regionState', 'distinct', 'township'])
            ->latest()
            ->paginate(10);

        return view('report.inactive-schools', compact('schools'));
    }

    public function inactiveSchools(Request $request)
    {
        try {
            $ids = $request->input('ids');

            if (!$ids) {
                return back()->with('error', 'No records selected.');
            }

            if (!is_array($ids)) {
                $ids = explode(',', $ids);
            }

            SchoolInfo::whereIn('id', $ids)->update([
                'is_inactive' => 1,
                'reason' => $request->reason,
                'inactive_date' => \Carbon\Carbon::createFromFormat('d/m/Y', $request->inactive_date),
            ]);

            return back()->with('success', 'School(s) marked as inactive!');
        } catch (\Exception $e) {
            \Log::error($e->getMessage());
            // dd($e->getMessage());
            return back()->with('error', 'Something went wrong.');
        }
    }

    public function exportInactiveSchoolsExcel(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();

        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name');

        if (app()->getLocale() == 'mm') {
            $session_year = NumberHelper::ConvertNoEngToMm($current_school_session_name);
        } else {
            $session_year = $current_school_session_name;
        }

        $camps = $this->schoolInfos->getinactiveSchool($request);
        return Excel::download(
            new ReportInactiveCampExcel($camps, $session_year),
            'inactivecamps-report.xlsx'
        );
    }

    public function destroyAllCamps(Request $request)
    {
        try {
            $ids = $request->input('ids'); // from JS (comma separated or array)

            if (!$ids) {
                return back()->with('error', 'No records selected.');
            }

            // convert to array if string
            if (!is_array($ids)) {
                $ids = explode(',', $ids);
            }

            SchoolInfo::whereIn('id', $ids)->delete();

            return back()->with('success', __('localizationkeys.SchoolInfoDeletedSuccessfully'));
        } catch (\Exception $e) {
            \Log::error($e->getMessage());

            return back()->with(
                'error',
                "We can't delete this record because it is being used by another program."
            );
        }
    }

}
