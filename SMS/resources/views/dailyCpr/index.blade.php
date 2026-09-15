@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10 mt-3">
                <h4 class="fw-bold">@lang('localizationkeys.Daily5CRecordsList')</h4>
                {{-- Filters --}}
                <div class="mb-2 mt-4 bg-white-10 p-4" style="border-radius: 10px">
                    <form method="GET" action="{{ route('daily-cpr.index') }}" class="row mb-4 align-items-end g-2">
                        <div class="col-md-4 col-lg-3">
                            <label class="form-label">@lang('localizationkeys.Class')</label>
                            <select name="class_id" class="form-select">
                                <option value="">@lang('localizationkeys.AllClasses')</option>
                                @foreach($school_classes as $class)
                                    <option value="{{ $class->id }}" {{ $classId == $class->id ? 'selected' : '' }}>
                                        {{ $class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>
                        <div class="col-md-4 col-lg-3">
                            <label class="form-label">@lang('localizationkeys.FromDate')</label>
                            <input type="text" id="recorded_date_from" name="recorded_date_from" class="form-control"
                                value="{{ \Carbon\Carbon::parse($recorded_date_from)->format('d/m/Y') }}">
                        </div>
                        <div class="col-md-4 col-lg-3">
                            <label class="form-label">@lang('localizationkeys.ToDate')</label>
                            <input type="text" id="recorded_date_to" name="recorded_date_to" class="form-control"
                                value="{{ \Carbon\Carbon::parse($recorded_date_to)->format('d/m/Y') }}">
                        </div>
                        {{-- Buttons --}}
                        <div class="col-lg-3 d-flex justify-content-end gap-2 mt-2">
                            <button type="submit" class="btn btn-outline-primary">
                                @lang('localizationkeys.Search')
                            </button>
                            <a href="#" id="daily-cpr-btn" class="btn btn-outline-primary">
                                @lang('localizationkeys.AddDaily5C')
                            </a>
                        </div>
                    </form>
                    {{--daily 5c list--}}
                    @if($records->count())
                        @php
                            //  Group by CLASS
                            $groupedByClass = $records->groupBy('class_id');
                        @endphp
                        @foreach($groupedByClass as $classId => $classRecords)
                            @php
                                $className = optional($classRecords->first()->class)->class_name ?? '-';
                                //  Group by DATE
                                $groupedByDate = $classRecords->groupBy(function ($item) {
                                    return \Carbon\Carbon::parse($item->recorded_at)->toDateString();
                                });
                            @endphp

                            {{-- CLASS HEADER --}}
                            <div class="mb-4">
                                <div class="bg-light px-3 py-2">
                                    <strong>{{ $className }}</strong>
                                </div>
                                @foreach($groupedByDate as $date => $dateRecords)
                                    @php
                                        //  Group by STUDENT
                                        $students = $dateRecords->groupBy('student_id');
                                    @endphp
                                    {{-- DATE HEADER --}}
                                    <div class="bg-white border px-3 py-2 mt-2 fw-bold d-flex justify-content-between align-items-center">
                                        {{ \Carbon\Carbon::parse($date)->format('d M Y') }}
                                        <a href="{{ route('daily-cpr.print', ['date' => $date,'class_id' => $classId]) }}"
                                                class="btn btn-outline-dark" target="_blank">
                                                @lang('localizationkeys.Print')
                                            </a>
                                    </div>
                                    <div class="table-responsive" style="height: 450px;">
                                        <table class="table table-bordered table-hover align-middle mb-3 overflow-auto">
                                            <thead class="text-center" style="background-color: rgb(216, 228, 232)">
                                                <tr>
                                                    <th>#</th>
                                                    <th style="width:220px">
                                                        @lang('localizationkeys.Students')
                                                    </th>
                                                    {{-- 5C CRITERIA --}}
                                                    @foreach($criteria as $c)
                                                        <th style="width:180px">
                                                            {!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name) !!}
                                                        </th>
                                                    @endforeach
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @php
                                                $index=1;
                                                @endphp
                                                @foreach($students as $studentId => $studentRecords)
                                                    @php
                                                        $student = $studentRecords->first()->student;
                                                        $criteriaGrades = $studentRecords->keyBy('assessment_criteria_id');
                                                    @endphp
                                                    <tr>
                                                        <td>{{ $index++ }}</td>
                                                        {{-- STUDENT NAME --}}
                                                        <td>
                                                            <strong>{{ $student->first_name ?? '-' }}</strong>
                                                        </td>
                                                        {{-- GRADES: A / B / C / D --}}
                                                        @foreach($criteria as $c)
                                                            @php
                                                                $gradeRecord = $criteriaGrades[$c->id] ?? null;
                                                            @endphp
                                                            <td class="text-center">
                                                                <select class="form-select form-select-sm grade-dropdown" data-record-id="{{ $gradeRecord->id ?? 0 }}" style="width: 80px; display:inline-block;">
                                                                    @foreach(['A', 'B', 'C', 'D'] as $g)
                                                                        <option value="{{ $g }}" {{ ($gradeRecord->grade ?? '') === $g ? 'selected' : '' }}>
                                                                            {{ $g }}
                                                                        </option>
                                                                    @endforeach
                                                                </select>
                                                            </td>
                                                        @endforeach
                                                    </tr>
                                                @endforeach
                                            </tbody>
                                        </table>
                                    </div>
                                @endforeach
                            </div>
                        @endforeach
                        {{-- Pagination --}}
                        {{-- <div class="mt-3">
                            {{ $records->appends(request()->query())->links() }}
                        </div> --}}
                    @else
                        <div class="alert alert-warning">
                            @lang('localizationkeys.NoDataFound')
                        </div>
                    @endif
                    {{-- ================= END DAILY CPR LIST ================= --}}
                </div>
            </div>
        </div>
    </div>

    {{-- Mobile / Desktop Button --}}
    <script>

        document.addEventListener("DOMContentLoaded", function () {
            const btn = document.getElementById("daily-cpr-btn");
            const updateBtn = () => {
                btn.href = window.innerWidth < 1024
                    ? "{{ route('daily-cpr.mobile') }}"
                    : "{{ route('daily-cpr.create') }}";
            };
            updateBtn();
            window.addEventListener("resize", updateBtn);
        });
       
        flatpickr('#recorded_date_from, #recorded_date_to', {
            enableTime: false,
            dateFormat: "d/m/Y",
        });

    </script>
   <script>
document.addEventListener("DOMContentLoaded", function () {

    // Grade dropdown AJAX
    document.querySelectorAll('.grade-dropdown').forEach(function(select) {
        select.addEventListener('change', function() {
            const recordId = this.dataset.recordId;
            const grade = this.value;

            if(!recordId) return; // skip if no record ID

            fetch("{{ route('daily-cpr.update-grade') }}", {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-TOKEN': '{{ csrf_token() }}'
                },
                body: JSON.stringify({ id: recordId, grade: grade })
            })
            .then(response => response.json())
            .then(data => {
                if(data.success) {
                    // Optional: show success feedback
                    this.style.borderColor = "green";
                    setTimeout(() => this.style.borderColor = "", 1000);
                } else {
                    alert('Failed to update grade: ' + (data.message || 'Unknown error'));
                }
            })
            .catch(err => {
                console.error(err);
                alert('Something went wrong: ' + err);
            });
        });
    });
});
</script>
@endsection