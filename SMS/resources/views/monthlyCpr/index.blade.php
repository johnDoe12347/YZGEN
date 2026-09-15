@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
         @php
            $role = Auth::user()->role;
            $userRole = \App\Models\Role::where('name', $role)->first();
        @endphp
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <h3 class="my-3">@lang('localizationkeys.Monthly5CRecordsList')</h3>
            <!-- Filter Form -->
            <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                @if(Auth::check() && ($role == 'Admin' || ($userRole && $userRole->is_system_admin)))
                <form method="GET" action="{{ route('monthly-cpr.index') }}" class="row mb-4 align-items-end">
                    
                    <div class="col-6 col-md-4 col-lg-3">
                        <label class="form-label">@lang('localizationkeys.SelectClass')</label>
                        <select name="class_id" class="form-select" onchange="this.form.submit()">
                            <option value="">@lang('localizationkeys.AllClasses')</option>
                            @foreach($school_classes as $class)
                                <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                    {{ $class->class_name }}
                                </option>
                            @endforeach
                        </select>
                    </div>

                    {{-- <div class="col-6 col-md-4 col-lg-3">
                        <label class="form-label">@lang('localizationkeys.SelectMonth')</label>
                        <select name="month" class="form-select" onchange="this.form.submit()">
                            <option value="">@lang('localizationkeys.AllMonths')</option>
                            @foreach([
                                '06'=>'June','07'=>'July','08'=>'August','09'=>'September',
                                '10'=>'October','11'=>'November','12'=>'December',
                                '01'=>'January','02'=>'February','03'=>'March',
                                '04'=>'April','05'=>'May'
                            ] as $key=>$label)
                                <option value="{{ $key }}" {{ request('month') == $key ? 'selected' : '' }}>
                                    {{ $label }}
                                </option>
                            @endforeach
                        </select>
                    </div> --}}

                    <div class="col-12 col-md-4 col-lg-3">
                        <label class="form-label">@lang('localizationkeys.SearchStudentByName')</label>
                        <input type="text" name="search" class="form-control"
                               value="{{ request('search') }}" placeholder="Student name">
                    </div>
                    <div class="col mt-2 d-flex justify-content-end">
                        <a href="#" class="btn btn-outline-primary" id="monthly-cpr-btn">
                             @lang('localizationkeys.AddMonthly5C')
                        </a>
                    </div>
                </form>
                @endif
                @if($cprs->count())
                    @if(auth()->user()->role == 'Student')
                        @php
                            $months = [
                                '06' => 'June',
                                '07' => 'July',
                                '08' => 'August',
                                '09' => 'September',
                                '10' => 'October',
                                '11' => 'November',
                                '12' => 'December',
                                '01' => 'January',
                                '02' => 'February',
                            ];

                            $cprsByMonth = $cprs
                                ->groupBy(fn($item) => \Carbon\Carbon::parse($item->assessment_month)->format('m'))
                                ->map(fn($monthGroup) => $monthGroup->keyBy('criteria_id'));

                            $student = $cprs->first()->student;
                        @endphp

                    <div class="mb-3">
                        <div class="bg-light px-3 py-2">
                            <strong>
                                {{ $student->promotion->id_card_number ?? '-' }}
                                / {{ $student->first_name }}
                            </strong>
                        </div>

                            <div class="table-responsive">
                                <table class="table table-bordered table-hover align-middle">
                                    <thead class="text-center" style="background-color: rgb(216, 228, 232)">
                                        <tr>
                                            <th>@lang('localizationkeys.Month')</th>
                                            @foreach($criteria as $c)
                                                <th style="width:220px">
                                                    {!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name) !!}
                                                </th>
                                            @endforeach
                                        </tr>
                                    </thead>

                                    <tbody>
                                        @foreach($months as $monthKey => $monthLabel)
                                            <tr>
                                                <td>{{ $monthLabel }}</td>

                                                @foreach($criteria as $c)
                                                    @php
                                                        $cpr = $cprsByMonth[$monthKey][$c->id] ?? null;
                                                    @endphp

                                                    <td class="text-center">
                                                        {{ $cpr->grade ?? '-' }}
                                                    </td>
                                                @endforeach
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    @else
                        @php
                            $groupedCprs = $cprs->getCollection()->groupBy('student_id');
                            $months = [
                                '06' => 'June',
                                '07' => 'July',
                                '08' => 'August',
                                '09' => 'September',
                                '10' => 'October',
                                '11' => 'November',
                                '12' => 'December',
                                '01' => 'January',
                                '02' => 'February',
                            ];
                        @endphp

                            @foreach($groupedCprs as $studentId => $studentCprs)

                                @php
                                    $student = $studentCprs->first()->student;

                                    $cprsByMonth = $studentCprs
                                        ->groupBy(fn($item) => \Carbon\Carbon::parse($item->assessment_month)->format('m'))
                                        ->map(fn($monthGroup) => $monthGroup->keyBy('criteria_id'));
                                @endphp

                                <div class="mb-3">
                                    <div class="bg-light px-3 py-2">
                                        <strong>
                                            {{ $student->promotion->id_card_number ?? '-' }}
                                            / {{ $student->first_name }}
                                        </strong>
                                    </div>

                                    <div class="table-responsive">
                                        <table class="table table-bordered table-hover align-middle">
                                            <thead class="text-center" style="background-color: rgb(216, 228, 232)">
                                                <tr>
                                                    <th>@lang('localizationkeys.Month')</th>
                                                    @foreach($criteria as $c)
                                                        <th style="width:220px">
                                                            {!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name) !!}
                                                        </th>
                                                    @endforeach
                                                </tr>
                                            </thead>

                                            <tbody>
                                                @foreach($months as $monthKey => $monthLabel)
                                                    <tr>
                                                        <td>{{ $monthLabel }}</td>

                                                        @foreach($criteria as $c)
                                                            @php
                                                                $cpr = $cprsByMonth[$monthKey][$c->id] ?? null;
                                                            @endphp

                                                            <td class="text-center">
                                                                @if($cpr)
                                                                    <a href="{{ route('monthly-cpr.edit', $cpr->id) }}"
                                                                    class="fw-bold text-dark"
                                                                    style="text-decoration:none;">
                                                                        {{ $cpr->grade }}
                                                                    </a>
                                                                @else
                                                                    -
                                                                @endif
                                                            </td>
                                                        @endforeach
                                                    </tr>
                                                @endforeach
                                            </tbody>
                                        </table>
                                    </div>
                                </div>

                        @endforeach

                            <div class="mt-3">
                                {{ $cprs->appends(request()->query())->links() }}
                            </div>

                        @endif

                    @else
                        <div class="alert alert-warning">
                            @lang('localizationkeys.NoDataFound')
                        </div>
                    @endif

            </div>
        </div>
    </div>
</div>

<script>
document.addEventListener("DOMContentLoaded", function () {
    const btn = document.getElementById("monthly-cpr-btn");
    const updateBtn = () => {
        btn.href = window.innerWidth < 1024
            ? "{{ route('monthly-cpr.mobile') }}"
            : "{{ route('monthly-cpr.create') }}";
    };
    updateBtn();
    window.addEventListener("resize", updateBtn);
});
</script>
@endsection
