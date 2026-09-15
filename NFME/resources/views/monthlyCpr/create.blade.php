@extends('layouts.app')

@section('content')
    <style>
        .grade-selector .btn-check:checked+.btn {
            background-color: #0d6efd !important;
            color: #fff !important;
        }

        html,
        body {
            overflow-x: hidden;
        }

        .table-responsive {
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
        }
    </style>

    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col-lg-10 mt-3">
                <div class="d-flex justify-content-between align-items-center flex-wrap mb-3">
                    <p class="fw-bold fs-4 mb-0">@lang('localizationkeys.Monthly5C')</p>

                    {{-- Class & Month Filter --}}
                    <form method="GET" action="{{ route('monthly-cpr.create') }}"
                        class="d-flex flex-wrap gap-3 align-items-end">
                        <div class="mx-3">
                            <label for="class_id" class="form-label mx-5 mb-1">@lang('localizationkeys.SelectClass')</label>
                            <select name="class_id" id="class_id" class="form-select mx-5" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $school_class)
                                    <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                        {{ $school_class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <div class="mx-3">
                            <label for="month" class="form-label mx-4 mb-1">@lang('localizationkeys.SelectMonth')</label>
                            <select name="month" id="month" class="form-select mx-4" onchange="this.form.submit()">
                                <option value="" selected>@lang('localizationkeys.AllMonths')</option>
                                <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June</option>
                                <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July</option>
                                <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August</option>
                                <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September</option>
                                <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October</option>
                                <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November</option>
                                <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December</option>
                                <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>January</option>
                                <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>February</option>
                                <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March</option>
                                <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April</option>
                                <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May</option>
                            </select>
                        </div>

                        <div class="d-flex align-items-end">
                            <a href="{{ route('monthly-cpr.index') }}" class="btn btn-outline-primary"><i class="fa-solid fa-list-ul"></i> @lang('localizationkeys.Monthly5CList')</a>
                        </div>
                    </form>
                </div>

                <p class="text-success fw-bold">
                    The system will calculate the Monthly 5C’s Grades based on the available Daily 5C’s records.
                </p>

                @if(isset($students) && count($students) > 0)
                    <form action="{{ route('monthly-cpr.store') }}" method="POST">
                        @csrf
                        <input type="hidden" name="class_id" value="{{ $class_id }}">
                        <input type="hidden" name="month" value="{{ $month }}">

                        {{-- Monthly CPR Table --}}
                        <div class="table-responsive border bg-white-10">
                            <div class="m-3 border rounded" >
                                <table class="table text-center table-hover">
                                    <thead style="position: sticky; top: 0; background-color:rgb(216, 228, 232); vertical-align: middle">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.Students')</th>
                                            @foreach ($criteria as $c)
                                                <th class="text-center" style="width: 220px">{!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name ?? '-') !!}</th>
                                            @endforeach
                                            <th>@lang('localizationkeys.Note')</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @foreach ($students as $index => $student)
                                            <tr>
                                                <td>{{ $index + 1 }}</td>
                                                <td>{{ $student->student->first_name }}</td>

                                                @foreach ($criteria as $c)
                                                    @php
                                                        $studentId = $student->student->id;
                                                        $grade = $student_averages[$studentId][$c->id]
                                                            ?? ($student_averages[$studentId][$c->id][0]->grade ?? '');
                                                        $note = $students_with_cprs[$studentId][$c->id][0]->notes ?? '';
                                                    @endphp
                                                    <td class="text-center">
                                                        <div class="grade-selector">
                                                            @foreach(['A', 'B', 'C', 'D'] as $g)
                                                                <input type="radio" class="btn-check"
                                                                    name="student_cpr[{{ $studentId }}][{{ $c->id }}]"
                                                                    id="grade-{{ $studentId }}-{{ $c->id }}-{{ $g }}"
                                                                    value="{{ $g }}" autocomplete="off" {{ $grade == $g ? 'checked' : '' }}>
                                                                <label class="btn border"
                                                                    for="grade-{{ $studentId }}-{{ $c->id }}-{{ $g }}">
                                                                    {{ $g }}
                                                                </label>
                                                            @endforeach
                                                        </div>
                                                    </td>
                                                @endforeach

                                                <td>
                                                    <input type="text" class="form-control"
                                                        name="notes[{{ $student->student->id }}][general]"
                                                        value="{{ $note }}">
                                                </td>
                                            </tr>
                                        @endforeach
                                    </tbody>
                                </table>
                                 {{$students->appends(request()->query())->links()}}
                            </div>
                        </div>

                        <div class="mt-3 d-flex justify-content-end">
                            <button type="submit" class="btn btn-primary d-flex"
                                onclick="return confirm('Are you sure to save monthly CPR records?')">
                                <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                            </button>
                        </div>
                    </form>
                @endif
            </div>
        </div>
    </div>
    <script>
    document.querySelectorAll('.grade-selector input[type="radio"]').forEach(radio => {
    radio.addEventListener('click', function() {
        if (this.previousChecked) {
            this.checked = false;
        }
        this.previousChecked = this.checked;
    });

    radio.addEventListener('change', function() {
        this.previousChecked = this.checked;
    });
});
</script>
@endsection
