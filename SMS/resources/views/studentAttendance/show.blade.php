@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <div class="d-flex justify-content-between align-items-center">
                    <p class="fw-bold fs-4">@lang('localizationkeys.AttendanceListHistory')</p>
                </div>
                <form method="GET" action="{{ route('studentAttendance.showAttendanceById', request()->route('id')) }}">
                    <div class="row g-2 ">
                        <div class="col-md-3">
                            <label class="form-label">@lang('localizationkeys.FromDate')</label>
                            <input type="text" placeholder="dd/mm/yyyy" id="from_date" autocomplete="off"
                                name="recorded_date_from" class="form-control" value="{{ request('recorded_date_from') }}">
                        </div>

                        <div class="col-md-3">
                            <label class="form-label">@lang('localizationkeys.ToDate')</label>
                            <input type="text" placeholder="dd/mm/yyyy" id="to_date" autocomplete="off"
                                name="recorded_date_to" class="form-control" value="{{ request('recorded_date_to') }}">
                        </div>
                        
                          <div class="col-md-4 col-lg-3 col d-flex align-items-end">
                           <button type="submit" class="btn btn-outline-primary w-100">
                            <i class="fa-solid fa-magnifying-glass" style="font-size: 13px"></i>
                                @lang('localizationkeys.Search')
                            </button>
                        
                        <!-- Button aligned to right -->
                       
                            <a  class="btn btn-outline-primary w-100 ms-2" href="{{ url()->previous() }}">
                                    @lang('localizationkeys.Back')
                                </a>
                         </div>
                    </div>
                </form>

                {{-- Attendance Table --}}
                <div class="table-responsive bg-white-10 p-4" style="border-radius: 10px;">
                    <table class="table table-bordered bg-white">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.StudentName')</th>
                                <th>@lang('localizationkeys.Class')</th>
                                <th>@lang('localizationkeys.AttendanceDate')</th>
                                <th>@lang('localizationkeys.Status')</th>
                                <th>@lang('localizationkeys.Remarks')</th>
                            </tr>
                        </thead>

                        <tbody>
                            @forelse($attendances as $index => $attendance)
                                <tr>
                                    <td>{{ $attendances->firstItem() + $index }}</td>
                                    <td>{{ optional($attendance->student)->first_name ?? 'Unknown' }}</td>
                                    <td>{{ optional($attendance->class)->class_name ?? 'N/A' }}</td>
                                    <td>{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}</td>
                                    <td>{{ ucfirst($attendance->status) }}</td>
                                    <td>{{ $attendance->remarks }}</td>
                                </tr>
                            @empty
                                <tr>
                                    <td colspan="6" class="text-center">No records found.</td>
                                </tr>
                            @endforelse
                        </tbody>
                    </table>
                    <div class="mt-3">
                        {{ $attendances->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function () {
            flatpickr("#from_date", {
                enableTime: false,
                dateFormat: "d/m/Y"
            });
            flatpickr("#to_date", {
                enableTime: false,
                dateFormat: "d/m/Y"
            });
        });
    </script>
@endsection