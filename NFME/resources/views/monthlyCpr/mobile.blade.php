@extends('layouts.app')

@section('content')
    <style>
        .grade-selector .btn-check:checked + .btn {
            background-color: #0d6efd !important;
            color: #fff !important;
        }
    </style>

    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <p class="fw-bold fs-4 mt-2 mb-0">@lang('localizationkeys.Monthly5C')</p>
            <div class="col-lg-10 mt-3 bg-white-10 ">
                <p class="text-success fw-bold pt-2" style="font-size: 12px">@lang('localizationkeys.MonthlyText')</p>

                {{-- Class & Month Filter --}}
                <form method="GET" action="{{ route('monthly-cpr.mobile') }}">
                    <div class="row my-3">
                        <!-- Class select -->
                        <div class="col-6">
                            <label for="class_id" class="form-label mx-2 mb-1 fs-6">@lang('localizationkeys.Class')</label>
                            <select name="class_id" id="class_id" class="form-select mx-2"
                                onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.SelectClass')</option>
                                @foreach($school_classes as $school_class)
                                    <option value="{{ $school_class->id }}" {{ request('class_id') == $school_class->id ? 'selected' : '' }}>
                                        {{ $school_class->class_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <!-- Month select -->
                        <div class="col-6 col-md-3">
                            <label for="month" class="form-label">@lang('localizationkeys.SelectMonth')</label>
                            <select name="month" id="month" class="form-select" onchange="this.form.submit()">
                                <option value="">@lang('localizationkeys.AllMonths')</option>
                                <option value="06" {{ request('month') == '06' ? 'selected' : '' }}>June</option>
                                <option value="07" {{ request('month') == '07' ? 'selected' : '' }}>July</option>
                                <option value="08" {{ request('month') == '08' ? 'selected' : '' }}>August</option>
                                <option value="09" {{ request('month') == '09' ? 'selected' : '' }}>September</option>
                                <option value="10" {{ request('month') == '10' ? 'selected' : '' }}>October</option>
                                <option value="11" {{ request('month') == '11' ? 'selected' : '' }}>November</option>
                                <option value="12" {{ request('month') == '12' ? 'selected' : '' }}>December</option>
                                <option value="01" {{ request('month') == '01' ? 'selected' : '' }}>Junuary</option>
                                <option value="02" {{ request('month') == '02' ? 'selected' : '' }}>Febuary</option>
                                <option value="03" {{ request('month') == '03' ? 'selected' : '' }}>March</option>
                                <option value="04" {{ request('month') == '04' ? 'selected' : '' }}>April</option>
                                <option value="05" {{ request('month') == '05' ? 'selected' : '' }}>May</option>
                            </select>
                        </div>
                        {{-- <div class="row"> --}}
                            <div class="col-12 mt-1">
                                <label for="student_id" class="form-label mb-1 fs-6">@lang('localizationkeys.StudentName')</label>
                                <select name="student_id" id="student_id" class="form-select" onchange="this.form.submit()">
                                    <option value="">@lang('localizationkeys.AllStudents')</option>
                                    @foreach($students_dropdown as $student)
                                        <option value="{{ $student->student->id }}" {{ request('student_id') == $student->student->id ? 'selected' : '' }}>
                                            {{$student->id_card_number}}/{{ $student->student->first_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                        {{-- </div> --}}
                    </div>
                </form>

                {{-- Monthly CPR Cards --}}
                @if(isset($students) && count($students) > 0)
                    <form action="{{ route('monthly-cpr.store') }}" method="POST">
                        @csrf
                        <input type="hidden" name="class_id" value="{{ request('class_id') }}">
                        <input type="hidden" name="month" value="{{ request('month') }}">

                        <div class="d-block d-md-none" style="font-size: 14px">
                            @foreach($studentByStudentId as $student)
                                <div class="card mb-3">
                                    <div class="card-header fw-bold">
                                        {{ $student->id_card_number }}/{{ $student->student->first_name }}
                                    </div>
                                    <div class="card-body">
                                        @foreach($criteria as $c)
                                            @php
                                                $studentId = $student->student->id;
                                                $grade = $student_averages[$studentId][$c->id]
                                                    ?? ($students_with_cprs[$studentId][$c->id][0]->grade ?? '');
                                                $note = $students_with_cprs[$studentId][$c->id][0]->notes ?? '';
                                            @endphp

                                            <div class="row mb-2">
                                                <div class="col-5">
                                                    <p class="mb-1 text-start">
                                                        {!! \Mews\Purifier\Facades\Purifier::clean($c->criteria_name) !!}
                                                    </p>
                                                </div>
                                                <div class="grade-selector col-7">
                                                    @foreach(['A','B','C','D'] as $g)
                                                        <input type="radio" class="btn-check"
                                                            name="student_cpr[{{ $studentId }}][{{ $c->id }}]"
                                                            id="monthly-grade-{{ $studentId }}-{{ $c->id }}-{{ $g }}"
                                                            value="{{ $g }}" autocomplete="off" {{ $grade == $g ? 'checked' : '' }}>
                                                        <label class="btn border"
                                                            for="monthly-grade-{{ $studentId }}-{{ $c->id }}-{{ $g }}">
                                                            {{ $g }}
                                                        </label>
                                                    @endforeach
                                                </div>
                                            </div>

                                            {{-- <input type="text" class="form-control form-control-sm mb-2"
                                                placeholder="Notes..."
                                                name="notes[{{ $studentId }}][{{ $c->id }}]"
                                                value="{{ $note }}"> --}}
                                        @endforeach
                                    </div>
                                </div>
                            @endforeach
                        </div>

                        <div class="d-grid">
                            <button type="submit" class="btn btn-primary"
                                onclick="return confirm('Are you sure to save monthly CPR records?')">
                                @lang('localizationkeys.Save')
                            </button>
                        </div>
                    </form>
                @endif
            </div>
        </div>
    </div>
    <script>
        document.querySelectorAll('.grade-selector input[type="radio"]').forEach(radio => {
            radio.addEventListener('click', function () {
                if (this.previousChecked) {
                    this.checked = false;
                }
                this.previousChecked = this.checked;
            });

            radio.addEventListener('change', function () {
                this.previousChecked = this.checked;
            });
        });
    </script>
@endsection
