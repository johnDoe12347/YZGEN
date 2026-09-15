@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <h3 class="my-3">@lang('localizationkeys.QuarterlyCprRecordsList')</h3>

                        @if(session('success'))
                            <div class="alert alert-success">
                                {{ session('success') }}
                            </div>
                        @endif
                        <!-- Filter Form -->
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                            <form method="GET" action="{{ route('quarly-cpr.index') }}" class="row mb-4 align-items-end">
                                <div class="col-md-4 col-lg-3">
                                    <label for="class_id" class="form-label">@lang('localizationkeys.SelectClass')</label>
                                    <select name="class_id" id="class_id" class="form-select" onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.AllClasses')</option>
                                        @foreach($school_classes as $class)
                                            <option value="{{ $class->id }}" {{ request('class_id') == $class->id ? 'selected' : '' }}>
                                                {{ $class->class_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                <div class="col-md-4 col-lg-3">
                                    <label for="chapter_end_type_id"
                                        class="form-label">@lang('localizationkeys.SelectChpaterEndType')</label>
                                    <select name="chapter_end_type_id" id="chapter_end_type_id" class="form-select"
                                        onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.AllTypes')</option>
                                        @foreach($chapter_end_types as $chapter_end_type)
                                            <option value="{{ $chapter_end_type->id }}" {{ request('chapter_end_type_id') == $chapter_end_type->id ? 'selected' : '' }}>
                                                {{ $chapter_end_type->chapter_end_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                <div class="col-md-4 col-lg-3">
                                    <label for="search"
                                        class="form-label">@lang('localizationkeys.SearchStudentByName')</label>
                                    <input type="text" id="search" name="search" class="form-control"
                                        value="{{ request('search') }}" placeholder="Enter student name">
                                </div>
                                <div class="col d-flex justify-content-start align-items-end justify-content-md-end mt-2 mt-lg-0 mb-md-0">
                                    <a href="{{ route('quarly-cpr.create') }}" class="btn btn-outline-primary"
                                        style="width: fit-content">
                                        @lang('localizationkeys.AddQuarterlyCpr')
                                    </a>
                                </div>
                            </form>

                            <!-- CPR Records -->
                            @if(count($cprs))
                                <div class="table-responsive">
                                    @php
                                        $groupedCprs = $cprs->getCollection()->groupBy('student_id');
                                        $Sindex = 0;
                                    @endphp
                                    @foreach($groupedCprs as $studentId => $studentCprs)
                                        @php
                                            $Sindex++;
                                            $student = $studentCprs->first()->student;
                                        @endphp
                                        <div class="mb-3">
                                            <div
                                                class="bg-light d-flex flex-wrap justify-content-between align-items-center px-3 py-2">
                                                <h5 class="mb-0 fs-6 fs-md-5">
                                                    ({{$Sindex}})
                                                    @lang('localizationkeys.StudentId'):
                                                    {{ $student->promotion->id_card_number ?? '-' }}
                                                    @lang('localizationkeys.Name'): {{ $student->first_name }}
                                                </h5>
                                            </div>
                                            <div class="table-responsive">
                                                <table class="table table-bordered table-hover align-middle bg-white-10">
                                                    <thead class="table-secondary">
                                                        <tr>
                                                            <th>#</th>
                                                            <th>@lang('localizationkeys.Subjects')</th>
                                                            <th>@lang('localizationkeys.ChapterEndType')</th>
                                                            <th>@lang('localizationkeys.Grade')</th>
                                                            <th>@lang('localizationkeys.Note')</th>
                                                            <th>@lang('localizationkeys.Actions')</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        @foreach($studentCprs as $i => $cpr)
                                                            <tr>
                                                                <td>{{ $cprs->firstItem() + $i }}</td>
                                                                <td>{{ $cpr->course->course_name ?? '-' }}</td>
                                                                <td>{{ $cpr->chapterEndType->chapter_end_name ?? '-' }}</td>
                                                                <td>{{ $cpr->grade ?? '-' }}/{{ $cpr->marks ?? '-' }}</td>
                                                                <td>{{ $cpr->notes ?? '-' }}</td>
                                                                <td>
                                                                    <a href="{{ route('quarly-cpr.edit', $cpr->id) }}"
                                                                        class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                                    <form action="{{ route('quarly-cpr.destroy', $cpr->id) }}"
                                                                        method="POST" style="display:inline-block;"
                                                                        onsubmit="return confirm('Are you sure you want to delete this CPR?');">
                                                                        @csrf
                                                                        @method('DELETE')
                                                                        <button type="submit" class="btn btn-sm btn-outline-danger">
                                                                            @lang('localizationkeys.Delete')
                                                                        </button>
                                                                    </form>
                                                                </td>
                                                            </tr>
                                                        @endforeach
                                                    </tbody>
                                                </table>
                                                <div class="mt-3">
                                                    {{ $cprs->appends(request()->query())->links() }}
                                                </div>
                                            </div>
                                        </div>
                                    @endforeach
                                </div>                              
                            @else
                                <div class="alert alert-warning mt-4">@lang('localizationkeys.NoDataFound')</div>
                            @endif
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        let searchTimeout;
        document.getElementById('search').addEventListener('keyup', function () {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                this.form.submit();
            }, 500);
        });
        window.onload = function () {
            const searchInput = document.getElementById('search');
            if (searchInput) {
                searchInput.focus();
                const val = searchInput.value;
                searchInput.value = '';
                searchInput.value = val;
            }
        };
    </script>
@endsection