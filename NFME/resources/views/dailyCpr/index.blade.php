@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">

                <h4 class="fw-bold">@lang('localizationkeys.Daily5CRecordsList')</h4>

                {{-- Filters --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form method="GET" action="{{ route('daily-cpr.index') }}" class="row g-2 mb-3">
                        <div class="col-md-2">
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
                        <div class="col-md-3">
                            <label class="form-label">@lang('localizationkeys.FromDate')</label>
                            <input type="date" name="recorded_date_from" class="form-control"value="{{ $recorded_date_from }}">
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">@lang('localizationkeys.ToDate')</label>
                            <input type="date" name="recorded_date_to" class="form-control" value="{{ $recorded_date_to }}">
                        </div>
                        <div class="col d-flex align-items-end">
                            <button type="submit" class="btn btn-outline-primary w-100"><i
                                    class="fa-solid fa-magnifying-glass" style="font-size: 13px"></i>
                                @lang('localizationkeys.Search')</button>
                        </div>
                        <div class="col d-flex align-items-end">
                            <a href="#" id="daily-cpr-btn" class="btn btn-outline-primary w-100"><i
                                    class="fa-solid fa-plus"></i> @lang('localizationkeys.AddDaily5C')</a>
                        </div>
                    </form>

                    {{-- Table --}}
                    <div class="table-responsive">
                        <div>
                            <table class="table table-bordered table-striped" id="dailycpr-list">
                                <thead class="table-light">
                                    <tr>
                                        <th>#</th>
                                        <th>@lang('localizationkeys.Students')</th>
                                        <th>@lang('localizationkeys.Class')</th>
                                        <th>@lang('localizationkeys.5CsType')</th>
                                        <th>@lang('localizationkeys.Status')</th>
                                        <th>@lang('localizationkeys.Grade')</th>
                                        <th>@lang('localizationkeys.Note')</th>
                                        <th>@lang('localizationkeys.RecordedAt')</th>
                                        <th>@lang('localizationkeys.Teacher')</th>
                                        <th>@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @forelse ($records as $index => $record)
                                        <tr>
                                            <td>{{ $index + 1 }}</td>
                                            <td>{{ $record->student->first_name ?? '-' }}</td>
                                            <td>{{ $record->class->class_name ?? '-' }}</td>
                                            <td>{!! \Mews\Purifier\Facades\Purifier::clean($record->assessmentCriteria->criteria_name ?? '-') !!}
                                            </td>
                                            <td>{{ $record->status }}</td>
                                            <td>{{ $record->grade }}</td>
                                            <td>{{ $record->notes ?? '-' }}</td>
                                            <td>{{ \Carbon\Carbon::parse($record->recorded_at)->toDateString() }}</td>
                                            <td>{{ $record->teacher->first_name ?? '-' }}</td>
                                            @if ($record->status !== 'REVIEWED')
                                                <td>
                                                    <a href="{{route('daily-cpr.edit', $record->id)}}"
                                                        class="btn btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                                    <form action="{{route('daily-cpr.destroy', $record->id)}}" method="POST"
                                                        class="d-inline" onsubmit="return confirm('Are you sure to delete')">
                                                        @csrf
                                                        @method ('DELETE')
                                                        <button type="submit"
                                                            class="btn btn-outline-danger">@lang('localizationkeys.Delete')</button>
                                                    </form>
                                                </td>
                                            @endif
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="9" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                            {{ $records->appends(request()->query())->links() }}
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const btn = document.getElementById("daily-cpr-btn");
            if (window.innerWidth < 768) {
                // Mobile
                btn.href = "{{ route('daily-cpr.mobile') }}";
            } else {
                // Desktop
                btn.href = "{{ route('daily-cpr.create') }}";
            }

            // Also update on resize (optional)
            window.addEventListener("resize", function () {
                if (window.innerWidth < 768) {
                    btn.href = "{{ route('daily-cpr.mobile') }}";
                } else {
                    btn.href = "{{ route('daily-cpr.create') }}";
                }
            });
        });
    </script>

@endsection