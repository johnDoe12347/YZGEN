<?php

namespace App\Repositories;

use App\Interfaces\ReportInterface;
use App\Models\SchoolInfo;
use App\Models\Students;
use Carbon\Carbon;
use Illuminate\Http\Request;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;

class ReportRepository implements ReportInterface
{

    public function getStudentsReportList($request, $current_school_session_id, $isPrint = false)
    {
        // If dates are not selected, return empty result
        if (!$request->filled('from_date') || !$request->filled('to_date')) {
            if ($isPrint) {
                return collect();
            }
            return new LengthAwarePaginator([], 0, 10, 1, ['path' => request()->url(), 'query' => request()->query()]);
        }
        $query = Students::with('schoolInfo');
        if (Auth::check() && Auth::user()->role === 'TownshipUserRole') {
            $query->where('township_id', Auth::user()->township_id);
        }
        $fromDate = null;
        $toDate = null;
        if ($request->filled('from_date')) {
            $fromDate = Carbon::createFromFormat('d-m-Y', $request->from_date)->format('Y-m-d');
        }
        if ($request->filled('to_date')) {
            $toDate = Carbon::createFromFormat('d-m-Y', $request->to_date)->format('Y-m-d');
        }
        // Student must still be active until the report date
        if ($toDate) {
            $query->where(function ($q) use ($toDate) {
                $q->whereNull('inactive_date')
                    ->orWhereDate('inactive_date', '>', $toDate);
            });
        }
        // Promotion filtering
        $query->whereHas('promotions', function ($q) use ($current_school_session_id, $toDate) {
            $q->where('session_id', $current_school_session_id);
            // Only limit by TO DATE so previous data is included
            if ($toDate) {
                $q->whereDate('created_at', '<=', $toDate);
            }
        });
        // Organization filter
        if (!empty($request->school_organization)) {
            $query->whereHas('schoolInfo', function ($q) use ($request) {
                $q->where('school_organization', $request->school_organization);
            });
        }
        if ($isPrint) {
            return $query->get(); // for print
        }
        return $query->paginate(10)->withQueryString();
    }

    // camp report list
    public function getCampsReportList($request, $isPrint = false)
    {
        // Do not show anything until user selects dates
        if (!$request->filled('from_date') || !$request->filled('to_date')) {
            if ($isPrint) {
                return collect();
            }
            return new LengthAwarePaginator([], 0, 10, 1, ['path' => request()->url(), 'query' => request()->query()]);
        }
        $query = SchoolInfo::query();
        // Filter by organization
        if (!empty($request->school_organization)) {
            $query->where('school_organization', $request->school_organization);
        }
        // Filter by From Date
        if ($request->filled('from_date')) {
            $fromDate = Carbon::createFromFormat('d-m-Y', $request->from_date)->format('Y-m-d');
        }
        // Filter by To Date
        if ($request->filled('to_date')) {
            $toDate = Carbon::createFromFormat('d-m-Y', $request->to_date)->format('Y-m-d');
            $query->whereDate('created_at', '<=', $toDate);
        }
        if ($toDate) {
            $query->where(function ($q) use ($toDate) {
                $q->whereNull('inactive_date')
                    ->orWhereDate('inactive_date', '>', $toDate);
            });
        }
        if ($isPrint) {
            return $query->get(); // for print
        }
        return $query->paginate(10)->withQueryString();
    }

    public function getGrandTotalReport($request, $current_school_session_id, $isPrint = false)
    {
        $month = $request->month ?? null;
        $schoolOrganization = $request->school_organization ?? null;

        // Determine dates if provided
        $fromDate = $request->filled('from_date') ? Carbon::createFromFormat('d-m-Y', $request->from_date)->format('Y-m-d') : null;
        $toDate = $request->filled('to_date') ? Carbon::createFromFormat('d-m-Y', $request->to_date)->format('Y-m-d') : null;
        if ($month) {
            $endDate = Carbon::parse($month)->endOfMonth();
            $toDate = $toDate ? ($toDate < $endDate ? $toDate : $endDate) : $endDate;
        }

        $regionCounts = DB::table('students as s')
            ->join('school_infos as si', 'si.id', '=', 's.school_info_id')
            ->join('promotions as p', 'p.student_id', '=', 's.id')
            ->where('p.session_id', $current_school_session_id)
            ->where('s.is_inactive', 0)
            ->when($toDate, fn($q) => $q->whereDate('s.created_at', '<=', $toDate))
            ->select(
                'si.regions_state_id',
                DB::raw('COUNT(DISTINCT si.distinct_id) as region_distinct_count'),
                DB::raw('COUNT(DISTINCT si.township_id) as region_township_count'),
                DB::raw('COUNT(DISTINCT si.id) as region_camp_count')
            )
            ->groupBy('si.regions_state_id');

        $query = DB::table('students as s')
            ->join('promotions as p', 'p.student_id', '=', 's.id')
            ->leftJoin('school_infos as si', 'si.id', '=', 's.school_info_id')
            ->leftJoin('regions_states as rs', 'rs.id', '=', 'si.regions_state_id')
            ->leftJoin('distincts as d', 'd.id', '=', 'si.distinct_id')
            ->leftJoin('townships as t', 't.id', '=', 'si.township_id')
            ->leftJoinSub($regionCounts, 'rc', function ($join) {
                $join->on('rc.regions_state_id', '=', 'si.regions_state_id');
            })
            ->where('s.is_inactive', 0)
            ->where('p.session_id', $current_school_session_id);

        // Filter by school organization
        if (!empty($schoolOrganization)) {
            $query->where('si.school_organization', $schoolOrganization);
        }

        // Filter by toDate if set
        if ($toDate) {
            $query->whereDate('s.created_at', '<=', $toDate);
        }

        $query->groupBy(
            'rs.id',
            'rs.region_state_name',
            'd.id',
            'd.distinct_name',
            't.id',
            't.township_name',
            'si.school_organization',
            'si.id',
            'si.school_name',
            'rc.region_distinct_count',
            'rc.region_township_count',
            'rc.region_camp_count'
        );

        $query->selectRaw("
            rs.id as region_id,
            rs.region_state_name as region_name,

            d.id as district_id,
            d.distinct_name as distinct_name,

            t.id as township_id,
            t.township_name as township_name,

            si.school_organization,
            si.id as camp_id,
            si.school_name as camp_name,

            SUM(CASE WHEN s.level = 'Level-1' THEN 1 ELSE 0 END) as level1_count,
            SUM(CASE WHEN s.level = 'Level-2' THEN 1 ELSE 0 END) as level2_count,
            SUM(CASE WHEN s.level = 'Level-3' THEN 1 ELSE 0 END) as level3_count,

            COUNT(DISTINCT s.id) as total_students,

            rc.region_distinct_count,
            rc.region_township_count,
            rc.region_camp_count
        ");

        $query->orderBy('region_name')
            ->orderBy('distinct_name')
            ->orderBy('township_name')
            ->orderBy('school_organization')
            ->orderBy('camp_name');

        $result = $isPrint ? $query->get() : $query->paginate(10)->withQueryString();

        // Adjust region totals for printing
        if ($isPrint) {
            $result = $result->groupBy('region_id')->map(function ($rows) {
                $distinctCount = $rows->pluck('district_id')->unique()->count();
                $townshipCount = $rows->pluck('township_id')->unique()->count();
                $campCount = $rows->pluck('camp_id')->unique()->count();

                foreach ($rows as $row) {
                    $row->region_distinct_count = $distinctCount;
                    $row->region_township_count = $townshipCount;
                    $row->region_camp_count = $campCount;
                }
                return $rows;
            })->flatten();
        }

        return $result;
    }
}
